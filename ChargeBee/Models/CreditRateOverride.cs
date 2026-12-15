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
        public static SetCreditRateOverrideRequest SetCreditRateOverride(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "set_credit_rate_override");
            var request = new SetCreditRateOverrideRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("creditRateOverride");
            request.SetTelemetryOperation("setCreditRateOverride");
            return request;
        }
        public static RetrieveCreditRateOverrideRequest RetrieveCreditRateOverride(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "credit_rate_override");
            var request = new RetrieveCreditRateOverrideRequest(url, HttpMethod.GET);
            request.SetTelemetryResource("creditRateOverride");
            request.SetTelemetryOperation("retrieveCreditRateOverride");
            return request;
        }
        public static RemoveCreditRateOverrideRequest RemoveCreditRateOverride(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "remove_credit_rate_override");
            var request = new RemoveCreditRateOverrideRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("creditRateOverride");
            request.SetTelemetryOperation("removeCreditRateOverride");
            return request;
        }
        public static CancelScheduledCreditRateOverrideChangeRequest CancelScheduledCreditRateOverrideChange(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "cancel_scheduled_credit_rate_override_change");
            var request = new CancelScheduledCreditRateOverrideChangeRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("creditRateOverride");
            request.SetTelemetryOperation("cancelScheduledCreditRateOverrideChange");
            return request;
        }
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
        public VersionStatusEnum? VersionStatus 
        {
            get { return GetEnum<VersionStatusEnum>("version_status", false); }
        }
        public CreditRateOverrideScheduledOverride ScheduledOverride 
        {
            get { return GetSubResource<CreditRateOverrideScheduledOverride>("scheduled_override"); }
        }
        
        #endregion
        
        #region Requests
        public class SetCreditRateOverrideRequest : EntityRequest<SetCreditRateOverrideRequest> 
        {
            public SetCreditRateOverrideRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

            public SetCreditRateOverrideRequest SubscriptionId(string subscriptionId) 
            {
                m_params.Add("subscription_id", subscriptionId);
                return this;
            }
            public SetCreditRateOverrideRequest ConversionModel(CreditRateOverride.ConversionModelEnum conversionModel) 
            {
                m_params.Add("conversion_model", conversionModel);
                return this;
            }
            public SetCreditRateOverrideRequest PackageSize(decimal packageSize) 
            {
                m_params.AddOpt("package_size", packageSize);
                return this;
            }
            public SetCreditRateOverrideRequest CreditCost(decimal creditCost) 
            {
                m_params.Add("credit_cost", creditCost);
                return this;
            }
            public SetCreditRateOverrideRequest EffectiveFrom(long effectiveFrom) 
            {
                m_params.AddOpt("effective_from", effectiveFrom);
                return this;
            }
            public SetCreditRateOverrideRequest Note(string note) 
            {
                m_params.AddOpt("note", note);
                return this;
            }
        }
        public class RetrieveCreditRateOverrideRequest : EntityRequest<RetrieveCreditRateOverrideRequest> 
        {
            public RetrieveCreditRateOverrideRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

            public RetrieveCreditRateOverrideRequest SubscriptionId(string subscriptionId) 
            {
                m_params.Add("subscription_id", subscriptionId);
                return this;
            }
        }
        public class RemoveCreditRateOverrideRequest : EntityRequest<RemoveCreditRateOverrideRequest> 
        {
            public RemoveCreditRateOverrideRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

            public RemoveCreditRateOverrideRequest SubscriptionId(string subscriptionId) 
            {
                m_params.Add("subscription_id", subscriptionId);
                return this;
            }
            public RemoveCreditRateOverrideRequest Note(string note) 
            {
                m_params.AddOpt("note", note);
                return this;
            }
        }
        public class CancelScheduledCreditRateOverrideChangeRequest : EntityRequest<CancelScheduledCreditRateOverrideChangeRequest> 
        {
            public CancelScheduledCreditRateOverrideChangeRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

            public CancelScheduledCreditRateOverrideChangeRequest SubscriptionId(string subscriptionId) 
            {
                m_params.Add("subscription_id", subscriptionId);
                return this;
            }
            public CancelScheduledCreditRateOverrideChangeRequest Version(long version) 
            {
                m_params.Add("version", version);
                return this;
            }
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
        public enum VersionStatusEnum
        {

            UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
            dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
            [EnumMember(Value = "scheduled")]
            Scheduled,
            [EnumMember(Value = "current")]
            Current,
            [EnumMember(Value = "superseded")]
            Superseded,

        }

        #region Subclasses
        public class CreditRateOverrideScheduledOverride : Resource
        {
            public enum ConversionModelEnum
            {
                UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
                dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
                [EnumMember(Value = "unit")]
                Unit,
                [EnumMember(Value = "package")]
                Package,
            }

            public string Id {
                get { return GetValue<string>("id", true); }
            }

            public string MeteredFeatureId {
                get { return GetValue<string>("metered_feature_id", true); }
            }

            public string CreditUnitId {
                get { return GetValue<string>("credit_unit_id", true); }
            }

            public string Unit {
                get { return GetValue<string>("unit", false); }
            }

            public ConversionModelEnum? ConversionModel {
                get { return GetEnum<ConversionModelEnum>("conversion_model", false); }
            }

            public decimal? PackageSize {
                get { return GetValue<decimal?>("package_size", false); }
            }

            public decimal? CreditCost {
                get { return GetValue<decimal?>("credit_cost", false); }
            }

            public long? EffectiveFrom {
                get { return GetValue<long?>("effective_from", false); }
            }

            public long? Version {
                get { return GetValue<long?>("version", false); }
            }

            public DateTime? UpdatedAt {
                get { return GetDateTime("updated_at", false); }
            }

            public string Note {
                get { return GetValue<string>("note", false); }
            }

            public string CreatedBy {
                get { return GetValue<string>("created_by", false); }
            }

            public long? CreatedAt {
                get { return GetValue<long?>("created_at", false); }
            }

            public string UpdatedBy {
                get { return GetValue<string>("updated_by", false); }
            }

            public bool? Deleted {
                get { return GetValue<bool?>("deleted", false); }
            }

            public string SubscriptionId {
                get { return GetValue<string>("subscription_id", true); }
            }

            public long? CreditRateVersion {
                get { return GetValue<long?>("credit_rate_version", false); }
            }

        }

        #endregion
    }
}
