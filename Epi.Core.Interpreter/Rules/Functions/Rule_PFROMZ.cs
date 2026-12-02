using System;
using System.Linq;
using System.Text;
using com.calitha.goldparser;

namespace Epi.Core.AnalysisInterpreter.Rules
{
    /// <summary>
    /// Class for the unsupported PFROMZ reduction.
    /// </summary>
    public partial class Rule_PFROMZ : AnalysisRule
    {
        public Rule_PFROMZ(Rule_Context pContext, NonterminalToken pToken)
            : base(pContext)
        {
        }

        /// <summary>
        /// Reports that this reduction is no longer supported.
        /// </summary>
        public override object Execute()
        {
            throw new GeneralException("PFROMZ is no longer supported by Epi Info.");
        }
        
    }
}
