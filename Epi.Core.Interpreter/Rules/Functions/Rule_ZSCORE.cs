using com.calitha.goldparser;

namespace Epi.Core.AnalysisInterpreter.Rules
{
    /// <summary>
    /// Class for the unsupported ZSCORE reduction.
    /// </summary>
    public partial class Rule_ZSCORE : AnalysisRule
    {
        public Rule_ZSCORE(Rule_Context pContext, NonterminalToken pToken)
            : base(pContext)
        {
        }

        /// <summary>
        /// Reports that this reduction is no longer supported.
        /// </summary>
        public override object Execute()
        {
            throw new GeneralException("ZSCORE is no longer supported by Epi Info.");
        }
    }
}
