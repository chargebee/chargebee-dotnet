using System;
using System.IO;
using System.ComponentModel;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using ChargeBee.Internal;
using ChargeBee.Api;
using ChargeBee.Models.Enums;
using ChargeBee.Filters.Enums;

namespace ChargeBee.Models
{

    public class CriteriaSchema : Resource 
    {
    
        public CriteriaSchema() { }

        public CriteriaSchema(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                JObj = JToken.Parse(reader.ReadToEnd());
                apiVersionCheck (JObj);
            }
        }

        public CriteriaSchema(TextReader reader)
        {
            JObj = JToken.Parse(reader.ReadToEnd());
            apiVersionCheck (JObj);    
        }

        public CriteriaSchema(String jsonString)
        {
            JObj = JToken.Parse(jsonString);
            apiVersionCheck (JObj);
        }

        #region Methods
        #endregion
        
        #region Properties
        public OperandEnum? Operand 
        {
            get { return GetEnum<OperandEnum>("operand", false); }
        }
        public List<AllowedOperatorEnum> AllowedOperator 
        {
            get { return GetList<AllowedOperatorEnum>("allowed_operator"); }
        }
        public CriteriaValueSchema ValueSchema 
        {
            get { return GetSubResource<CriteriaValueSchema>("value_schema"); }
        }
        
        #endregion
        


        #region Subclasses

        #endregion
    }
}
