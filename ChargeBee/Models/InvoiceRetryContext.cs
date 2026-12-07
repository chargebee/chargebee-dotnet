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

    public class InvoiceRetryContext : Resource 
    {
    
        public InvoiceRetryContext() { }

        public InvoiceRetryContext(Stream stream)
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                JObj = JToken.Parse(reader.ReadToEnd());
                apiVersionCheck (JObj);
            }
        }

        public InvoiceRetryContext(TextReader reader)
        {
            JObj = JToken.Parse(reader.ReadToEnd());
            apiVersionCheck (JObj);    
        }

        public InvoiceRetryContext(String jsonString)
        {
            JObj = JToken.Parse(jsonString);
            apiVersionCheck (JObj);
        }

        #region Methods
        public static InvoiceRetryContextListRequest List()
        {
            string url = ApiUtil.BuildUrl("invoice_retry_contexts");
            var request = new InvoiceRetryContextListRequest(url);
            request.SetTelemetryResource("invoiceRetryContext");
            request.SetTelemetryOperation("list");
            return request;
        }
        #endregion
        
        #region Properties
        public string InvoiceId 
        {
            get { return GetValue<string>("invoice_id", true); }
        }
        public string RetrySegmentId 
        {
            get { return GetValue<string>("retry_segment_id", true); }
        }
        public string RetrySegmentName 
        {
            get { return GetValue<string>("retry_segment_name", false); }
        }
        public JToken RetrySettings 
        {
            get { return GetJToken("retry_settings", false); }
        }
        
        #endregion
        
        #region Requests
        public class InvoiceRetryContextListRequest : ListRequestBase<InvoiceRetryContextListRequest> 
        {
            public InvoiceRetryContextListRequest(string url) 
                    : base(url)
            {
            }

            public EnumFilter<Invoice.DunningStatusEnum, InvoiceRetryContextListRequest> InvoiceDunningStatus() 
            {
                return new EnumFilter<Invoice.DunningStatusEnum, InvoiceRetryContextListRequest>("invoice[dunning_status]", this);        
            }
            public StringFilter<InvoiceRetryContextListRequest> InvoiceId() 
            {
                return new StringFilter<InvoiceRetryContextListRequest>("invoice_id", this);        
            }
            public StringFilter<InvoiceRetryContextListRequest> RetrySegmentId() 
            {
                return new StringFilter<InvoiceRetryContextListRequest>("retry_segment_id", this);        
            }
        }
        #endregion


        #region Subclasses

        #endregion
    }
}
