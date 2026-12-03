using System;
using System.Data;
using Epi.ImportExport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Epi.UnitTests
{
    [TestClass]
    public class RowFilterConditionTests
    {
        private static readonly Func<string, string, string, object, RowFilterConditionBase>[] Factories =
        {
            (sql, column, parameter, value) => new TextRowFilterCondition(sql, column, parameter, value),
            (sql, column, parameter, value) => new NumberRowFilterCondition(sql, column, parameter, value),
            (sql, column, parameter, value) => new DateRowFilterCondition(sql, column, parameter, value),
            (sql, column, parameter, value) => new DateTimeRowFilterCondition(sql, column, parameter, value),
            (sql, column, parameter, value) => new YesNoRowFilterCondition(sql, column, parameter, value),
            (sql, column, parameter, value) => new CheckboxRowFilterCondition(sql, column, parameter, value)
        };

        [TestMethod]
        public void LegacyConstructorsPreserveSqlAndCreateTypedParameters()
        {
            DateTime date = new DateTime(2020, 3, 5, 12, 30, 0);
            object[] values = { "sample", 12, date, date, "1", "true" };
            object[] parameterValues = { "sample", 12, date, date, (short)1, true };
            DbType[] types = { DbType.String, DbType.Double, DbType.Date, DbType.DateTime2, DbType.Int16, DbType.Boolean };

            for (int i = 0; i < Factories.Length; i++)
            {
                RowFilterConditionBase filter = Factories[i]("[Column] = @original", "Column", "@original", values[i]);
                Assert.AreEqual("[Column] = @original", filter.Sql);
                Assert.AreEqual("Column", filter.ColumnName);
                Assert.AreEqual("@original", filter.Parameter.ParameterName);
                Assert.AreEqual(types[i], filter.Parameter.DbType);
                Assert.AreEqual(parameterValues[i], filter.Parameter.Value);

                filter.ParameterName = "@changed";
                Assert.AreEqual("[Column] = @original", filter.Sql);
            }
        }

        [TestMethod]
        public void LegacyConstructorsRejectNullValues()
        {
            foreach (var factory in Factories)
            {
                Exception failure = null;
                try
                {
                    factory("[Column] = @value", "Column", "@value", null);
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                Assert.IsNotNull(failure);
                Assert.AreEqual("Epi.InvalidInputException", failure.GetType().FullName);
            }
        }
    }
}
