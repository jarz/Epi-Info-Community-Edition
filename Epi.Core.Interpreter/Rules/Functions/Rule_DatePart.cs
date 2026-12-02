using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using com.calitha.goldparser;

namespace Epi.Core.AnalysisInterpreter.Rules
{
    /// <summary>
    /// Class for the Rule_DatePart reduction
    /// </summary>
    public abstract partial class Rule_DatePart : AnalysisRule
    {
        #region Private Variables

        private List<AnalysisRule> ParameterList = new List<AnalysisRule>();

        private FunctionUtils.DateInterval currentInterval;
        #endregion
        #region Constructors
        public Rule_DatePart(Rule_Context pContext, NonterminalToken pToken, FunctionUtils.DateInterval interval)
            : base(pContext)
        {
            currentInterval = interval;

            this.ParameterList = AnalysisRule.GetFunctionParameters(pContext, pToken);
        }
        #endregion
        #region Public Methods
        /// <summary>
        /// returns DatePart
        /// </summary>
        /// <returns>object</returns>
        public override object Execute()
        {
            object result = null;

            DateTime date1;
            if (DateTime.TryParse(this.ParameterList[0].Execute().ToString(), out date1))
            {
                result = FunctionUtils.GetDatePart(currentInterval, date1);
            }

            return result;
        }

        #endregion
    }

}
