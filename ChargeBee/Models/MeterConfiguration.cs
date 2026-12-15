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

    public class MeterConfiguration : Resource 
    {
    
        public MeterConfiguration() { }

        public MeterConfiguration(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                JObj = JToken.Parse(reader.ReadToEnd());
                apiVersionCheck (JObj);
            }
        }

        public MeterConfiguration(TextReader reader)
        {
            JObj = JToken.Parse(reader.ReadToEnd());
            apiVersionCheck (JObj);    
        }

        public MeterConfiguration(String jsonString)
        {
            JObj = JToken.Parse(jsonString);
            apiVersionCheck (JObj);
        }

        #region Methods
        public static ListRequest MeterConfigurationsForMeteredFeature(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "meter_configurations");
            var request = new ListRequest(url);
            request.SetTelemetryResource("meterConfiguration");
            request.SetTelemetryOperation("meterConfigurationsForMeteredFeature");
            return request;
        }
        public static UpsertMeterConfigurationsRequest UpsertMeterConfigurations(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "meter_configurations");
            var request = new UpsertMeterConfigurationsRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("meterConfiguration");
            request.SetTelemetryOperation("upsertMeterConfigurations");
            return request;
        }
        public static RemoveMeterConfigurationsRequest RemoveMeterConfigurations(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "meter_configurations", "remove");
            var request = new RemoveMeterConfigurationsRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("meterConfiguration");
            request.SetTelemetryOperation("removeMeterConfigurations");
            return request;
        }
        #endregion
        
        #region Properties
        public NameEnum? Name 
        {
            get { return GetEnum<NameEnum>("name", false); }
        }
        public DateTime? CreatedAt 
        {
            get { return GetDateTime("created_at", false); }
        }
        public DateTime? UpdatedAt 
        {
            get { return GetDateTime("updated_at", false); }
        }
        public JToken Value 
        {
            get { return GetJToken("value", false); }
        }
        
        #endregion
        
        #region Requests
        public class UpsertMeterConfigurationsRequest : EntityRequest<UpsertMeterConfigurationsRequest> 
        {
            public UpsertMeterConfigurationsRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

            public UpsertMeterConfigurationsRequest MeterConfigurationName(int index, MeterConfiguration.NameEnum meterConfigurationName) 
            {
                m_params.Add("meter_configurations[name][" + index + "]", meterConfigurationName);
                return this;
            }
            public UpsertMeterConfigurationsRequest MeterConfigurationValue(int index, JToken meterConfigurationValue) 
            {
                m_params.Add("meter_configurations[value][" + index + "]", meterConfigurationValue);
                return this;
            }
        }
        public class RemoveMeterConfigurationsRequest : EntityRequest<RemoveMeterConfigurationsRequest> 
        {
            public RemoveMeterConfigurationsRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

            public RemoveMeterConfigurationsRequest MeterConfigurationName(int index, MeterConfiguration.NameEnum meterConfigurationName) 
            {
                m_params.Add("meter_configurations[name][" + index + "]", meterConfigurationName);
                return this;
            }
        }
        #endregion

        public enum NameEnum
        {

            UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
            dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
            [EnumMember(Value = "usage_pdf_breakdown")]
            UsagePdfBreakdown,

        }

        #region Subclasses

        #endregion
    }
}
