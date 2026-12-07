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

    public class CreditRateOverride : Resource 
    {
    
        public CreditRateOverride() { }

        public CreditRateOverride(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                JObj = JToken.Parse(reader.ReadToEnd());
                apiVersionCheck (JObj);
            }
        }

        public CreditRateOverride(TextReader reader)
        {
            JObj = JToken.Parse(reader.ReadToEnd());
            apiVersionCheck (JObj);    
        }

        public CreditRateOverride(String jsonString)
        {
            JObj = JToken.Parse(jsonString);
            apiVersionCheck (JObj);
        }

        #region Methods
        #endregion
        
        #region Properties
        public string Id 
        {
            get { return GetValue<string>("id", true); }
        }
        public string MeteredFeatureId 
        {
            get { return GetValue<string>("metered_feature_id", true); }
        }
        public string CreditUnitId 
        {
            get { return GetValue<string>("credit_unit_id", true); }
        }
        public string Unit 
        {
            get { return GetValue<string>("unit", false); }
        }
        public ConversionModelEnum? ConversionModel 
        {
            get { return GetEnum<ConversionModelEnum>("conversion_model", false); }
        }
        public decimal? PackageSize 
        {
            get { return GetValue<decimal?>("package_size", false); }
        }
        public decimal? CreditCost 
        {
            get { return GetValue<decimal?>("credit_cost", false); }
        }
        public long? EffectiveFrom 
        {
            get { return GetValue<long?>("effective_from", false); }
        }
        public long? Version 
        {
            get { return GetValue<long?>("version", false); }
        }
        public long? ResourceVersion 
        {
            get { return GetValue<long?>("resource_version", false); }
        }
        public DateTime? UpdatedAt 
        {
            get { return GetDateTime("updated_at", false); }
        }
        public string Note 
        {
            get { return GetValue<string>("note", false); }
        }
        public string CreatedBy 
        {
            get { return GetValue<string>("created_by", false); }
        }
        public long? CreatedAt 
        {
            get { return GetValue<long?>("created_at", false); }
        }
        public string UpdatedBy 
        {
            get { return GetValue<string>("updated_by", false); }
        }
        public bool? Deleted 
        {
            get { return GetValue<bool?>("deleted", false); }
        }
        public string SubscriptionId 
        {
            get { return GetValue<string>("subscription_id", true); }
        }
        public long? CreditRateVersion 
        {
            get { return GetValue<long?>("credit_rate_version", false); }
        }
        
        #endregion
        

        public enum ConversionModelEnum
        {

            UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
            dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
            [EnumMember(Value = "unit")]
            Unit,
            [EnumMember(Value = "package")]
            Package,

        }

        #region Subclasses

        #endregion
    }
}
