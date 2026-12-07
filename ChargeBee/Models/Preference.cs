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

    public class Preference : Resource 
    {
    
        public Preference() { }

        public Preference(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                JObj = JToken.Parse(reader.ReadToEnd());
                apiVersionCheck (JObj);
            }
        }

        public Preference(TextReader reader)
        {
            JObj = JToken.Parse(reader.ReadToEnd());
            apiVersionCheck (JObj);    
        }

        public Preference(String jsonString)
        {
            JObj = JToken.Parse(jsonString);
            apiVersionCheck (JObj);
        }

        #region Methods
        public static PreferenceListRequest List()
        {
            string url = ApiUtil.BuildUrl("preferences");
            var request = new PreferenceListRequest(url);
            request.SetTelemetryResource("preference");
            request.SetTelemetryOperation("list");
            return request;
        }
        public static UpsertRequest Upsert()
        {
            string url = ApiUtil.BuildUrl("preferences");
            var request = new UpsertRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("preference");
            request.SetTelemetryOperation("upsert");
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
        public string Value 
        {
            get { return GetValue<string>("value", true); }
        }
        public int? Level 
        {
            get { return GetValue<int?>("level", false); }
        }
        public List<PreferenceCriteria> Criteria 
        {
            get { return GetResourceList<PreferenceCriteria>("criteria"); }
        }
        public bool? AllowOverrideInInterface 
        {
            get { return GetValue<bool?>("allow_override_in_interface", false); }
        }
        public bool? AllowOverrideInApi 
        {
            get { return GetValue<bool?>("allow_override_in_api", false); }
        }
        public DateTime? ModifiedAt 
        {
            get { return GetDateTime("modified_at", false); }
        }
        
        #endregion
        
        #region Requests
        public class PreferenceListRequest : ListRequestBase<PreferenceListRequest> 
        {
            public PreferenceListRequest(string url) 
                    : base(url)
            {
            }

            public EnumFilter<ChargeBee.Models.Enums.PreferenceGroupEnum, PreferenceListRequest> PreferenceGroup() 
            {
                return new EnumFilter<ChargeBee.Models.Enums.PreferenceGroupEnum, PreferenceListRequest>("preference_group", this);        
            }
        }
        public class UpsertRequest : EntityRequest<UpsertRequest> 
        {
            public UpsertRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

            public UpsertRequest PreferenceId(int index, string preferenceId) 
            {
                m_params.Add("preferences[id][" + index + "]", preferenceId);
                return this;
            }
            public UpsertRequest PreferenceValue(int index, string preferenceValue) 
            {
                m_params.Add("preferences[value][" + index + "]", preferenceValue);
                return this;
            }
            public UpsertRequest PreferenceAllowOverrideInInterface(int index, bool preferenceAllowOverrideInInterface) 
            {
                m_params.AddOpt("preferences[allow_override_in_interface][" + index + "]", preferenceAllowOverrideInInterface);
                return this;
            }
            public UpsertRequest PreferenceLevel(int index, int preferenceLevel) 
            {
                m_params.AddOpt("preferences[level][" + index + "]", preferenceLevel);
                return this;
            }
            public UpsertRequest PreferenceCriteria(int index, JArray preferenceCriteria) 
            {
                m_params.AddOpt("preferences[criteria][" + index + "]", preferenceCriteria);
                return this;
            }
        }
        #endregion


        #region Subclasses
        public class PreferenceCriteria : Resource
        {
            public enum OperatorEnum
            {
                UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
                dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
                [EnumMember(Value = "is")]
                Is,
                [EnumMember(Value = "in")]
                In,
            }

            public OperandEnum? Operand {
                get { return GetEnum<OperandEnum>("operand", false); }
            }

            public OperatorEnum? Operator {
                get { return GetEnum<OperatorEnum>("operator", false); }
            }

            public List<string> Values {
                get { return GetList<string>("values"); }
            }

        }

        #endregion
    }
}
