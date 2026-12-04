using System;
using System.Collections.Generic;
using System.Text;
using com.calitha.goldparser;
using System.Data;
using Epi;
using Epi.Data;
using Epi.Data.Services;
using Epi.DataSets;

namespace Epi.Core.EnterInterpreter.Rules
{
    class Rule_Undefine : EnterRule
    {
        private string _identifier = string.Empty;

        public Rule_Undefine(Rule_Context pContext, NonterminalToken pToken) : base(pContext)
        {
            _identifier = this.GetCommandElement(pToken.Tokens, 1);
        }

        /// <summary>
        /// performs execution of the UNDEFINE command
        /// </summary>
        /// <returns>object</returns>
        public override object Execute()
        {
            object results = null;
            EpiInfo.Plugin.IVariable variable = this.Context.CurrentScope.Resolve(_identifier);
            if (variable != null && variable.VariableScope == EpiInfo.Plugin.VariableScope.Permanent)
            {
                Rule_Context.DeletePermanentVariable(variable.Name);
            }
            this.Context.CurrentScope.Undefine(_identifier);
            return results;
        }
    }
}
