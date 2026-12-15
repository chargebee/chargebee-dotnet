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

    public class SubscriptionCreditRate : Resource 
    {
    
        public SubscriptionCreditRate() { }

        public SubscriptionCreditRate(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                JObj = JToken.Parse(reader.ReadToEnd());
                apiVersionCheck (JObj);
            }
        }

        public SubscriptionCreditRate(TextReader reader)
        {
            JObj = JToken.Parse(reader.ReadToEnd());
            apiVersionCheck (JObj);    
        }

        public SubscriptionCreditRate(String jsonString)
        {
            JObj = JToken.Parse(jsonString);
            apiVersionCheck (JObj);
        }

        #region Methods
        public static SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest ListSubscriptionCreditRatesForSubscription(string id)
        {
            string url = ApiUtil.BuildUrl("subscriptions", CheckNull(id), "credit_rates");
            var request = new SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest(url);
            request.SetTelemetryResource("subscriptionCreditRate");
            request.SetTelemetryOperation("listSubscriptionCreditRatesForSubscription");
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
        public StatusEnum? Status 
        {
            get { return GetEnum<StatusEnum>("status", false); }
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
        public ChangeOptionEnum? ChangeOption 
        {
            get { return GetEnum<ChangeOptionEnum>("change_option", false); }
        }
        public long? EffectiveFrom 
        {
            get { return GetValue<long?>("effective_from", false); }
        }
        public long? EffectiveTo 
        {
            get { return GetValue<long?>("effective_to", false); }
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
        public string SubscriptionId 
        {
            get { return GetValue<string>("subscription_id", true); }
        }
        public bool? IsOverridden 
        {
            get { return GetValue<bool?>("is_overridden", false); }
        }
        public long? CreditRateVersion 
        {
            get { return GetValue<long?>("credit_rate_version", false); }
        }
        public VersionStatusEnum? VersionStatus 
        {
            get { return GetEnum<VersionStatusEnum>("version_status", false); }
        }
        public SubscriptionCreditRateScheduledCreditRate ScheduledCreditRate 
        {
            get { return GetSubResource<SubscriptionCreditRateScheduledCreditRate>("scheduled_credit_rate"); }
        }
        public SubscriptionCreditRateScheduledOverride ScheduledOverride 
        {
            get { return GetSubResource<SubscriptionCreditRateScheduledOverride>("scheduled_override"); }
        }
        
        #endregion
        
        #region Requests
        public class SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest : ListRequestBase<SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest> 
        {
            public SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest(string url) 
                    : base(url)
            {
            }

            public StringFilter<SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest> MeteredFeatureId() 
            {
                return new StringFilter<SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest>("metered_feature_id", this).SupportsMultiOperators(true);        
            }
            public StringFilter<SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest> CreditUnitId() 
            {
                return new StringFilter<SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest>("credit_unit_id", this);        
            }
            public EnumFilter<SubscriptionCreditRate.StatusEnum, SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest> Status() 
            {
                return new EnumFilter<SubscriptionCreditRate.StatusEnum, SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest>("status", this);        
            }
            public BooleanFilter<SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest> IsOverridden() 
            {
                return new BooleanFilter<SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest>("is_overridden", this);        
            }
            
            public SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest SortByEffectiveFrom(SortOrderEnum order) {
                m_params.AddOpt("sort_by["+order.ToString().ToLower()+"]","effective_from");
                return this;
            }
            public SubscriptionCreditRateListSubscriptionCreditRatesForSubscriptionRequest SortByUpdatedAt(SortOrderEnum order) {
                m_params.AddOpt("sort_by["+order.ToString().ToLower()+"]","updated_at");
                return this;
            }
        }
        #endregion

        public enum StatusEnum
        {

            UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
            dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
            [EnumMember(Value = "active")]
            Active,
            [EnumMember(Value = "archived")]
            Archived,

        }
        public enum ConversionModelEnum
        {

            UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
            dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
            [EnumMember(Value = "unit")]
            Unit,
            [EnumMember(Value = "package")]
            Package,

        }
        public enum ChangeOptionEnum
        {

            UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
            dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
            [EnumMember(Value = "grandfathered")]
            Grandfathered,
            [EnumMember(Value = "end_of_term")]
            EndOfTerm,
            [EnumMember(Value = "immediately")]
            Immediately,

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
        public class SubscriptionCreditRateScheduledCreditRate : Resource
        {
            public enum StatusEnum
            {
                UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
                dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
                [EnumMember(Value = "active")]
                Active,
                [EnumMember(Value = "archived")]
                Archived,
            }
            public enum ConversionModelEnum
            {
                UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
                dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
                [EnumMember(Value = "unit")]
                Unit,
                [EnumMember(Value = "package")]
                Package,
            }
            public enum ChangeOptionEnum
            {
                UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
                dotnet-client version incompatibility. We suggest you to upgrade to the latest version */
                [EnumMember(Value = "grandfathered")]
                Grandfathered,
                [EnumMember(Value = "end_of_term")]
                EndOfTerm,
                [EnumMember(Value = "immediately")]
                Immediately,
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

            public StatusEnum? Status {
                get { return GetEnum<StatusEnum>("status", false); }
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

            public ChangeOptionEnum? ChangeOption {
                get { return GetEnum<ChangeOptionEnum>("change_option", false); }
            }

            public long? EffectiveFrom {
                get { return GetValue<long?>("effective_from", false); }
            }

            public long? EffectiveTo {
                get { return GetValue<long?>("effective_to", false); }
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

        }
        public class SubscriptionCreditRateScheduledOverride : Resource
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
