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

    public class PreferenceDefinition : Resource 
    {
    
        public PreferenceDefinition() { }

        public PreferenceDefinition(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                JObj = JToken.Parse(reader.ReadToEnd());
                apiVersionCheck (JObj);
            }
        }

        public PreferenceDefinition(TextReader reader)
        {
            JObj = JToken.Parse(reader.ReadToEnd());
            apiVersionCheck (JObj);    
        }

        public PreferenceDefinition(String jsonString)
        {
            JObj = JToken.Parse(jsonString);
            apiVersionCheck (JObj);
        }

        #region Methods
        public static PreferenceDefinitionListDefinitionsRequest ListDefinitions()
        {
            string url = ApiUtil.BuildUrl("preferences", "definitions");
            var request = new PreferenceDefinitionListDefinitionsRequest(url);
            request.SetTelemetryResource("preferenceDefinition");
            request.SetTelemetryOperation("listDefinitions");
            return request;
        }
        #endregion
        
        #region Properties
        public string Id 
        {
            get { return GetValue<string>("id", true); }
        }
        public PreferenceGroupEnum PreferenceGroup 
        {
            get { return GetEnum<PreferenceGroupEnum>("preference_group", true); }
        }
        public string MainGroup 
        {
            get { return GetValue<string>("main_group", true); }
        }
        public string SubGroup 
        {
            get { return GetValue<string>("sub_group", true); }
        }
        public string Description 
        {
            get { return GetValue<string>("description", true); }
        }
        [Obsolete]
        public string DocLink 
        {
            get { return GetValue<string>("doc_link", false); }
        }
        public AccessModeEnum AccessMode 
        {
            get { return GetEnum<AccessModeEnum>("access_mode", true); }
        }
        public bool OverridableInInterface 
        {
            get { return GetValue<bool>("overridable_in_interface", true); }
        }
        public bool OverridableInApi 
        {
            get { return GetValue<bool>("overridable_in_api", true); }
        }
        public ApplicabilityOperatorEnum? ApplicabilityOperator 
        {
            get { return GetEnum<ApplicabilityOperatorEnum>("applicability_operator", false); }
        }
        [Obsolete]
        public bool? IsNamespace 
        {
            get { return GetValue<bool?>("is_namespace", false); }
        }
        [Obsolete]
        public string KeyInternalName 
        {
            get { return GetValue<string>("key_internal_name", false); }
        }
        public List<Applicability> Applicability 
        {
            get { return GetResourceList<Applicability>("applicability"); }
        }
        public ValueSchema ValueSchema 
        {
            get { return GetSubResource<ValueSchema>("value_schema"); }
        }
        public List<CriteriaSchema> CriteriaSchema 
        {
            get { return GetResourceList<CriteriaSchema>("criteria_schema"); }
        }
        
        #endregion
        
        #region Requests
        public class PreferenceDefinitionListDefinitionsRequest : ListRequestBase<PreferenceDefinitionListDefinitionsRequest> 
        {
            public PreferenceDefinitionListDefinitionsRequest(string url) 
                    : base(url)
            {
            }

            public EnumFilter<ChargeBee.Models.Enums.PreferenceGroupEnum, PreferenceDefinitionListDefinitionsRequest> PreferenceGroup() 
            {
                return new EnumFilter<ChargeBee.Models.Enums.PreferenceGroupEnum, PreferenceDefinitionListDefinitionsRequest>("preference_group", this);        
            }
        }
        #endregion

        public enum ApplicabilityOperatorEnum
        {

            UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
            dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
            [EnumMember(Value = "and")]
            And,
            [EnumMember(Value = "or")]
            Or,

        }

        #region Subclasses

        #endregion
    }
}
