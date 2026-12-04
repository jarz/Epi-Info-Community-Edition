using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using Epi.Core.EnterInterpreter;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Epi.UnitTests.CheckCode
{
    /// <summary>
    /// Behaviour tests for the Desktop Enter check-code interpreter (Epi.Core.EnterInterpreter) driven through a
    /// recording IEnterInterpreterHost. Expected behaviour comes from the CDC Epi Info 7 User Guide, Chapter 13
    /// (https://stacks.cdc.gov/view/cdc/40256) and from the operator precedence encoded in
    /// Epi.Core.EnterInterpreter\grammar\EpiInfo.Enter.Grammar.grm.
    /// </summary>
    [TestClass]
    public class CheckCodeExecutionTests
    {
        private static RecordingEnterHost RunAfter(string fieldName, string statements, Action<RecordingEnterHost> setup = null)
        {
            RecordingEnterHost host = new RecordingEnterHost();
            if (setup != null)
            {
                setup(host);
            }

            EpiInterpreterParser parser = CheckCodeTestSupport.CreateInterpreter(host);
            parser.Execute("Field " + fieldName + "\r\nAfter\r\n" + statements + "\r\nEnd-After\r\nEnd-Field\r\n");
            Assert.IsFalse(parser.IsExecuteError, "Interpreter reported an execution error while registering the check code.");
            CheckCodeTestSupport.RunFieldAfter(parser, fieldName);
            return host;
        }

        private static double AssignedNumber(RecordingEnterHost host, string name)
        {
            Assert.IsTrue(host.Assigned.ContainsKey(name), name + " was not assigned. Calls: " + string.Join("; ", host.Calls));
            return Convert.ToDouble(host.Assigned[name]);
        }

        [TestMethod]
        public void Arithmetic_MultiplicationBindsTighterThanAddition()
        {
            // grammar: <Add Exp> ::= <Add Exp> '+' <Mult Exp> ...; <Mult Exp> ::= <Mult Exp> '*' <Negate Exp> ...
            RecordingEnterHost host = RunAfter("X", "ASSIGN Result = 2 + 3 * 4\r\nASSIGN Grouped = (2 + 3) * 4");
            Assert.AreEqual(14d, AssignedNumber(host, "Result"), 1e-12);
            Assert.AreEqual(20d, AssignedNumber(host, "Grouped"), 1e-12);
        }

        [TestMethod]
        public void Arithmetic_SubtractionAndDivisionAreLeftAssociative()
        {
            // grammar productions are left-recursive (<Add Exp> ::= <Add Exp> '-' <Mult Exp>).
            RecordingEnterHost host = RunAfter("X", "ASSIGN Diff = 10 - 4 - 3\r\nASSIGN Quot = 64 / 4 / 2");
            Assert.AreEqual(3d, AssignedNumber(host, "Diff"), 1e-12);
            Assert.AreEqual(8d, AssignedNumber(host, "Quot"), 1e-12);
        }

        [TestMethod]
        public void UserGuideBmiExample_UsesFieldValuesAndDocumentedFormula()
        {
            // User Guide 13-3, ASSIGN example 3: ASSIGN BMI = (Weight / (Height * Height)) * 703 (pounds, inches).
            RecordingEnterHost host = RunAfter("Height", "ASSIGN BMI = (Weight / (Height * Height)) * 703", h =>
            {
                h.SetField("Weight", EpiInfo.Plugin.DataType.Number, "150");
                h.SetField("Height", EpiInfo.Plugin.DataType.Number, "65");
            });

            Assert.AreEqual((150d / (65d * 65d)) * 703d, AssignedNumber(host, "BMI"), 1e-9);
        }

        [TestMethod]
        public void UserGuideConcatenationExample_JoinsTextWithAmpersand()
        {
            // User Guide 13-3, ASSIGN example 4.
            RecordingEnterHost host = RunAfter("MI", "ASSIGN ID = LastName & \" - \" & Sex & \" (\" & MI & \")\"", h =>
            {
                h.SetField("LastName", EpiInfo.Plugin.DataType.Text, "Smith");
                h.SetField("Sex", EpiInfo.Plugin.DataType.Text, "F");
                h.SetField("MI", EpiInfo.Plugin.DataType.Text, "J");
            });

            Assert.AreEqual("Smith - F (J)", Convert.ToString(host.Assigned["ID"]));
        }

        [TestMethod]
        public void UserGuideMinorExample_AssignsYesOnlyWhenConditionIsTrue()
        {
            // User Guide 13-2, ASSIGN example 2: IF Age < 18 THEN ASSIGN Minor = (+) END; (+) is Yes.
            const string code = "IF Age < 18 THEN\r\nASSIGN Minor = (+)\r\nEND";

            RecordingEnterHost child = RunAfter("Age", code, h => h.SetField("Age", EpiInfo.Plugin.DataType.Number, "12"));
            Assert.IsTrue(child.Assigned.ContainsKey("Minor"), "Minor should be assigned for Age 12.");
            Assert.AreEqual(true, Convert.ToBoolean(child.Assigned["Minor"]));

            RecordingEnterHost adult = RunAfter("Age", code, h => h.SetField("Age", EpiInfo.Plugin.DataType.Number, "40"));
            Assert.IsFalse(adult.Assigned.ContainsKey("Minor"), "No IF block commands run when the condition is false (13-22).");
        }

        [TestMethod]
        public void UserGuideHideUnhideExample_RunsIfOrElseBranch()
        {
            // User Guide 13-20 HIDE/UNHIDE example 1 and 13-22: ELSE commands run when the condition is false.
            const string code = "IF Sex = \"M\" THEN\r\nHIDE Pregnant\r\nHIDE ChildBirth\r\nELSE\r\nUNHIDE Pregnant\r\nUNHIDE ChildBirth\r\nEND-IF";

            RecordingEnterHost male = RunAfter("Sex", code, h => h.SetField("Sex", EpiInfo.Plugin.DataType.Text, "M"));
            CollectionAssert.AreEqual(new[] { "HIDE Pregnant", "HIDE ChildBirth" }, male.Calls.ToArray());

            RecordingEnterHost female = RunAfter("Sex", code, h => h.SetField("Sex", EpiInfo.Plugin.DataType.Text, "F"));
            CollectionAssert.AreEqual(new[] { "UNHIDE Pregnant", "UNHIDE ChildBirth" }, female.Calls.ToArray());
        }

        [TestMethod]
        public void HideFieldList_AndHideExcept_PassFieldNamesAndExceptFlagToHost()
        {
            // User Guide 13-20 example 3 (HIDE with several fields); grammar <Hide_Except_Statement> ::= HIDE '*' EXCEPT <IdentifierList>.
            RecordingEnterHost host = RunAfter("Sex", "HIDE Pregnant ChildBirth Complications\r\nHIDE * EXCEPT Sex Age");
            CollectionAssert.AreEqual(new[] { "HIDE Pregnant ChildBirth Complications", "HIDE * EXCEPT Sex Age" }, host.Calls.ToArray());
        }

        [TestMethod]
        public void UserGuideClearAndGotoExample_ClearsThenMovesCursor()
        {
            // User Guide 13-8, CLEAR example 3.
            const string code = "IF DOB > SurveyDate THEN\r\nCLEAR SurveyDate\r\nGOTO SurveyDate\r\nEND-IF";

            RecordingEnterHost invalid = RunAfter("SurveyDate", code, h =>
            {
                h.SetField("DOB", EpiInfo.Plugin.DataType.Number, "20");
                h.SetField("SurveyDate", EpiInfo.Plugin.DataType.Number, "10");
            });
            CollectionAssert.AreEqual(new[] { "CLEAR SurveyDate", "GOTO SurveyDate" }, invalid.Calls.ToArray());

            RecordingEnterHost valid = RunAfter("SurveyDate", code, h =>
            {
                h.SetField("DOB", EpiInfo.Plugin.DataType.Number, "10");
                h.SetField("SurveyDate", EpiInfo.Plugin.DataType.Number, "20");
            });
            Assert.AreEqual(0, valid.Calls.Count, "Nothing should run when DOB <= SurveyDate.");

            CultureInfo originalCulture = Thread.CurrentThread.CurrentCulture;
            try
            {
                string[] cultures = { "en-US", "en-GB" };
                DateTime[] expectedLiterals = { new DateTime(2020, 3, 4), new DateTime(2020, 4, 3) };
                for (int i = 0; i < cultures.Length; i++)
                {
                    Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(cultures[i]);

                    RecordingEnterHost literal = RunAfter("SurveyDate", "ASSIGN LiteralDate = 03/04/2020");
                    Assert.AreEqual(expectedLiterals[i], literal.Assigned["LiteralDate"], cultures[i] + " date literal.");

                    RecordingEnterHost later = RunAfter("SurveyDate", code, h =>
                    {
                        h.SetField("DOB", EpiInfo.Plugin.DataType.Date, "03/05/2020");
                        h.SetField("SurveyDate", EpiInfo.Plugin.DataType.Date, "03/04/2020");
                    });
                    CollectionAssert.AreEqual(new[] { "CLEAR SurveyDate", "GOTO SurveyDate" }, later.Calls.ToArray(), cultures[i]);

                    RecordingEnterHost same = RunAfter("SurveyDate", code, h =>
                    {
                        h.SetField("DOB", EpiInfo.Plugin.DataType.Date, "03/04/2020");
                        h.SetField("SurveyDate", EpiInfo.Plugin.DataType.Date, "03/04/2020");
                    });
                    Assert.AreEqual(0, same.Calls.Count, cultures[i] + " equal dates must not trigger the commands.");

                    RecordingEnterHost earlier = RunAfter("SurveyDate", code, h =>
                    {
                        h.SetField("DOB", EpiInfo.Plugin.DataType.Date, "03/04/2020");
                        h.SetField("SurveyDate", EpiInfo.Plugin.DataType.Date, "03/05/2020");
                    });
                    Assert.AreEqual(0, earlier.Calls.Count, cultures[i] + " earlier dates must not trigger the commands.");

                    RecordingEnterHost literalComparison = RunAfter("SurveyDate",
                        "IF DOB > 03/04/2020 THEN\r\nCLEAR SurveyDate\r\nGOTO SurveyDate\r\nEND-IF",
                        h => h.SetField("DOB", EpiInfo.Plugin.DataType.Date, "03/05/2020"));
                    CollectionAssert.AreEqual(new[] { "CLEAR SurveyDate", "GOTO SurveyDate" }, literalComparison.Calls.ToArray(), cultures[i]);
                }
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = originalCulture;
            }
        }

        [TestMethod]
        public void ClearWithSeveralFields_ClearsAllNamedFields()
        {
            // User Guide 13-7: "More than one field may be specified" (example 2: CLEAR DOB SurveyDate).
            RecordingEnterHost host = RunAfter("SurveyDate", "CLEAR DOB SurveyDate");
            CollectionAssert.AreEqual(new[] { "CLEAR DOB SurveyDate" }, host.Calls.ToArray());
        }

        [TestMethod]
        public void DefinedVariables_StoreStandardAndShareGlobalAcrossForms()
        {
            // User Guide 13-10: DEFINE creates a variable; STANDARD is the default scope and the variable lives in
            // check code (DefineVariables section), not in a form field.
            RecordingEnterHost host = new RecordingEnterHost();
            EpiInterpreterParser parser = CheckCodeTestSupport.CreateInterpreter(host);
            parser.Execute("DefineVariables\r\nDEFINE BodyMassIndex NUMERIC\r\nEnd-DefineVariables\r\nField Height\r\nAfter\r\nASSIGN BodyMassIndex = 6 * 7\r\nEnd-After\r\nEnd-Field\r\n");
            Assert.IsFalse(parser.IsExecuteError);

            CheckCodeTestSupport.RunFieldAfter(parser, "Height");

            EpiInfo.Plugin.IVariable variable = parser.RuleContext.CurrentScope.Resolve("BodyMassIndex");
            Assert.IsNotNull(variable, "DEFINE should create BodyMassIndex in the interpreter scope.");
            Assert.AreEqual(EpiInfo.Plugin.VariableScope.Standard, variable.VariableScope);
            Assert.AreEqual(EpiInfo.Plugin.DataType.Number, variable.DataType);
            Assert.AreEqual(42d, Convert.ToDouble(variable.Expression), 1e-12);
            Assert.IsFalse(host.Assigned.ContainsKey("BodyMassIndex"), "A defined variable must not be written to a form field.");

            parser.Execute("DefineVariables\r\nDEFINE BodyMassIndex NUMERIC\r\nEnd-DefineVariables\r\nField Height\r\nAfter\r\nUNDEFINE BodyMassIndex\r\nEnd-After\r\nEnd-Field\r\n");
            Assert.IsFalse(parser.IsExecuteError);
            CheckCodeTestSupport.RunFieldAfter(parser, "Height");
            Assert.IsNull(parser.RuleContext.CurrentScope.Resolve("BodyMassIndex"), "UNDEFINE should remove the standard variable.");

            SymbolTable globalScope = new SymbolTable("global", null);
            RecordingEnterHost parentHost = new RecordingEnterHost();
            EpiInterpreterParser parent = new EpiInterpreterParser(parentHost, globalScope);
            parent.Host = parentHost;
            parent.RuleContext.CurrentScope.Name = "ParentForm";
            parent.Execute("DefineVariables\r\nDEFINE PatientID GLOBAL TEXTINPUT\r\nEnd-DefineVariables\r\nField X\r\nAfter\r\nASSIGN PatientID = \"synthetic-id\"\r\nEnd-After\r\nEnd-Field\r\n");
            Assert.IsFalse(parent.IsExecuteError);
            CheckCodeTestSupport.RunFieldAfter(parent, "X");

            EpiInfo.Plugin.IVariable globalVariable = globalScope.Resolve("PatientID");
            Assert.IsNotNull(globalVariable, "GLOBAL should be defined in the shared root scope.");
            Assert.AreEqual(EpiInfo.Plugin.VariableScope.Global, globalVariable.VariableScope);
            Assert.AreEqual("synthetic-id", globalVariable.Expression);
            Assert.IsFalse(parentHost.Assigned.ContainsKey("PatientID"), "A global variable must not be written to a form field.");

            RecordingEnterHost childHost = new RecordingEnterHost();
            EpiInterpreterParser child = new EpiInterpreterParser(childHost, parent.RuleContext.CurrentScope);
            child.Host = childHost;
            child.RuleContext.CurrentScope.Name = "ChildForm";
            child.Execute("Field X\r\nAfter\r\nASSIGN Copy = PatientID\r\nASSIGN PatientID = \"child-id\"\r\nEnd-After\r\nEnd-Field\r\n");
            Assert.IsFalse(child.IsExecuteError);
            CheckCodeTestSupport.RunFieldAfter(child, "X");
            Assert.AreEqual("synthetic-id", childHost.Assigned["Copy"]);
            Assert.AreEqual("child-id", globalScope.Resolve("PatientID").Expression);
            Assert.IsFalse(childHost.Assigned.ContainsKey("PatientID"), "Updating a global must not write a form field.");

            child.Execute("Field X\r\nAfter\r\nUNDEFINE patientid\r\nUNDEFINE MissingVariable\r\nEnd-After\r\nEnd-Field\r\n");
            Assert.IsFalse(child.IsExecuteError);
            CheckCodeTestSupport.RunFieldAfter(child, "X");
            Assert.IsNull(globalScope.Resolve("PatientID"), "UNDEFINE should remove the shared global variable.");
        }
    }
}
