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

    public class CreditRate : Resource 
    {
    
        public CreditRate() { }

        public CreditRate(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                JObj = JToken.Parse(reader.ReadToEnd());
                apiVersionCheck (JObj);
            }
        }

        public CreditRate(TextReader reader)
        {
            JObj = JToken.Parse(reader.ReadToEnd());
            apiVersionCheck (JObj);    
        }

        public CreditRate(String jsonString)
        {
            JObj = JToken.Parse(jsonString);
            apiVersionCheck (JObj);
        }

        #region Methods
        public static CreateCreditRateRequest CreateCreditRate(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "create_credit_rate");
            var request = new CreateCreditRateRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("creditRate");
            request.SetTelemetryOperation("createCreditRate");
            return request;
        }
        public static UpdateCreditRateRequest UpdateCreditRate(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "update_credit_rate");
            var request = new UpdateCreditRateRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("creditRate");
            request.SetTelemetryOperation("updateCreditRate");
            return request;
        }
        public static RetrieveCreditRateRequest RetrieveCreditRate(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "credit_rate");
            var request = new RetrieveCreditRateRequest(url, HttpMethod.GET);
            request.SetTelemetryResource("creditRate");
            request.SetTelemetryOperation("retrieveCreditRate");
            return request;
        }
        public static SetCreditRateOverrideRequest SetCreditRateOverride(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "set_credit_rate_override");
            var request = new SetCreditRateOverrideRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("creditRate");
            request.SetTelemetryOperation("setCreditRateOverride");
            return request;
        }
        public static RetrieveCreditRateOverrideRequest RetrieveCreditRateOverride(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "credit_rate_override");
            var request = new RetrieveCreditRateOverrideRequest(url, HttpMethod.GET);
            request.SetTelemetryResource("creditRate");
            request.SetTelemetryOperation("retrieveCreditRateOverride");
            return request;
        }
        public static RemoveCreditRateOverrideRequest RemoveCreditRateOverride(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "remove_credit_rate_override");
            var request = new RemoveCreditRateOverrideRequest(url, HttpMethod.POST);
            request.SetTelemetryResource("creditRate");
            request.SetTelemetryOperation("removeCreditRateOverride");
            return request;
        }
        public static ListRequest ListCreditRateVersionsForMeteredFeature(string id)
        {
            string url = ApiUtil.BuildUrl("metered_features", CheckNull(id), "credit_rate_versions");
            var request = new ListRequest(url);
            request.SetTelemetryResource("creditRate");
            request.SetTelemetryOperation("listCreditRateVersionsForMeteredFeature");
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
        
        #endregion
        
        #region Requests
        public class CreateCreditRateRequest : EntityRequest<CreateCreditRateRequest> 
        {
            public CreateCreditRateRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

            public CreateCreditRateRequest CreditUnitId(string creditUnitId) 
            {
                m_params.Add("credit_unit_id", creditUnitId);
                return this;
            }
            public CreateCreditRateRequest ConversionModel(CreditRate.ConversionModelEnum conversionModel) 
            {
                m_params.Add("conversion_model", conversionModel);
                return this;
            }
            public CreateCreditRateRequest PackageSize(decimal packageSize) 
            {
                m_params.AddOpt("package_size", packageSize);
                return this;
            }
            public CreateCreditRateRequest CreditCost(decimal creditCost) 
            {
                m_params.Add("credit_cost", creditCost);
                return this;
            }
            public CreateCreditRateRequest Note(string note) 
            {
                m_params.AddOpt("note", note);
                return this;
            }
        }
        public class UpdateCreditRateRequest : EntityRequest<UpdateCreditRateRequest> 
        {
            public UpdateCreditRateRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

            public UpdateCreditRateRequest ChangeOption(CreditRate.ChangeOptionEnum changeOption) 
            {
                m_params.Add("change_option", changeOption);
                return this;
            }
            public UpdateCreditRateRequest ConversionModel(CreditRate.ConversionModelEnum conversionModel) 
            {
                m_params.AddOpt("conversion_model", conversionModel);
                return this;
            }
            public UpdateCreditRateRequest PackageSize(decimal packageSize) 
            {
                m_params.AddOpt("package_size", packageSize);
                return this;
            }
            public UpdateCreditRateRequest CreditCost(decimal creditCost) 
            {
                m_params.AddOpt("credit_cost", creditCost);
                return this;
            }
            public UpdateCreditRateRequest Note(string note) 
            {
                m_params.AddOpt("note", note);
                return this;
            }
        }
        public class RetrieveCreditRateRequest : EntityRequest<RetrieveCreditRateRequest> 
        {
            public RetrieveCreditRateRequest(string url, HttpMethod method) 
                    : base(url, method)
            {
            }

        }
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
            public SetCreditRateOverrideRequest ConversionModel(CreditRate.ConversionModelEnum conversionModel) 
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

        #region Subclasses

        #endregion
    }
}
