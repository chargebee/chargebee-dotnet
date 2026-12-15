using System;
using System.Collections.Generic;
using System.ComponentModel;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using ChargeBee.Models;

namespace ChargeBee.Internal
{
    public class ResultBase : JSONSupport
    {
        public ResultBase () { }

        internal ResultBase(string json)
        {
            if (!String.IsNullOrEmpty(json))
            {
                try
                {
                    m_jobj = JToken.Parse(json);
                }
                catch(JsonException e)
                {
                    throw new Exception("Not in JSON format. Probably not a ChargeBee response. \n " + json, e);
                }
            }
        }

        internal ResultBase(JToken jobj)
        {
            m_jobj = jobj;
        }
        public string ToJson()
        {

            return m_jobj.ToString(Formatting.None) ;
        }


        public AsyncResponseList AsyncResponseList
        {
            get {  return GetResource<AsyncResponseList>("async_response_list"); }
        }
        public AsyncResponse AsyncResponse
        {
            get {  return GetResource<AsyncResponse>("async_response"); }
        }
        public Subscription Subscription
        {
            get {  return GetResource<Subscription>("subscription"); }
        }
        public ContractTerm ContractTerm
        {
            get {  return GetResource<ContractTerm>("contract_term"); }
        }
        public Discount Discount
        {
            get {  return GetResource<Discount>("discount"); }
        }
        public AdvanceInvoiceSchedule AdvanceInvoiceSchedule
        {
            get {  return GetResource<AdvanceInvoiceSchedule>("advance_invoice_schedule"); }
        }
        public Customer Customer
        {
            get {  return GetResource<Customer>("customer"); }
        }
        public Hierarchy Hierarchy
        {
            get {  return GetResource<Hierarchy>("hierarchy"); }
        }
        public Contact Contact
        {
            get {  return GetResource<Contact>("contact"); }
        }
        public BusinessEntityTransfer BusinessEntityTransfer
        {
            get {  return GetResource<BusinessEntityTransfer>("business_entity_transfer"); }
        }
        public Token Token
        {
            get {  return GetResource<Token>("token"); }
        }
        public PaymentSource PaymentSource
        {
            get {  return GetResource<PaymentSource>("payment_source"); }
        }
        public GatewayPaymentMethodToken GatewayPaymentMethodToken
        {
            get {  return GetResource<GatewayPaymentMethodToken>("gateway_payment_method_token"); }
        }
        public ThirdPartyPaymentMethod ThirdPartyPaymentMethod
        {
            get {  return GetResource<ThirdPartyPaymentMethod>("third_party_payment_method"); }
        }
        public VaultedPaymentMethod VaultedPaymentMethod
        {
            get {  return GetResource<VaultedPaymentMethod>("vaulted_payment_method"); }
        }
        public VirtualBankAccount VirtualBankAccount
        {
            get {  return GetResource<VirtualBankAccount>("virtual_bank_account"); }
        }
        public Card Card
        {
            get {  return GetResource<Card>("card"); }
        }
        public PromotionalCredit PromotionalCredit
        {
            get {  return GetResource<PromotionalCredit>("promotional_credit"); }
        }
        public EmailLog EmailLog
        {
            get {  return GetResource<EmailLog>("email_log"); }
        }
        public GatewayRequestLog GatewayRequestLog
        {
            get {  return GetResource<GatewayRequestLog>("gateway_request_log"); }
        }
        public GatewayWebhookLog GatewayWebhookLog
        {
            get {  return GetResource<GatewayWebhookLog>("gateway_webhook_log"); }
        }
        public Invoice Invoice
        {
            get {  return GetResource<Invoice>("invoice"); }
        }
        public PaymentReferenceNumber PaymentReferenceNumber
        {
            get {  return GetResource<PaymentReferenceNumber>("payment_reference_number"); }
        }
        public PaymentSchedule PaymentSchedule
        {
            get {  return GetResource<PaymentSchedule>("payment_schedule"); }
        }
        public TaxWithheld TaxWithheld
        {
            get {  return GetResource<TaxWithheld>("tax_withheld"); }
        }
        public CreditNote CreditNote
        {
            get {  return GetResource<CreditNote>("credit_note"); }
        }
        public UnbilledCharge UnbilledCharge
        {
            get {  return GetResource<UnbilledCharge>("unbilled_charge"); }
        }
        public Order Order
        {
            get {  return GetResource<Order>("order"); }
        }
        public Gift Gift
        {
            get {  return GetResource<Gift>("gift"); }
        }
        public Transaction Transaction
        {
            get {  return GetResource<Transaction>("transaction"); }
        }
        public Dispute Dispute
        {
            get {  return GetResource<Dispute>("dispute"); }
        }
        public HostedPage HostedPage
        {
            get {  return GetResource<HostedPage>("hosted_page"); }
        }
        public Estimate Estimate
        {
            get {  return GetResource<Estimate>("estimate"); }
        }
        public Quote Quote
        {
            get {  return GetResource<Quote>("quote"); }
        }
        public QuotedSubscription QuotedSubscription
        {
            get {  return GetResource<QuotedSubscription>("quoted_subscription"); }
        }
        public QuotedCharge QuotedCharge
        {
            get {  return GetResource<QuotedCharge>("quoted_charge"); }
        }
        public QuotedRamp QuotedRamp
        {
            get {  return GetResource<QuotedRamp>("quoted_ramp"); }
        }
        public QuotedDeltaRamp QuotedDeltaRamp
        {
            get {  return GetResource<QuotedDeltaRamp>("quoted_delta_ramp"); }
        }
        public BillingConfiguration BillingConfiguration
        {
            get {  return GetResource<BillingConfiguration>("billing_configuration"); }
        }
        public QuoteLineGroup QuoteLineGroup
        {
            get {  return GetResource<QuoteLineGroup>("quote_line_group"); }
        }
        public QuoteEntitlement QuoteEntitlement
        {
            get {  return GetResource<QuoteEntitlement>("quote_entitlement"); }
        }
        public CpqQuoteSignature CpqQuoteSignature
        {
            get {  return GetResource<CpqQuoteSignature>("cpq_quote_signature"); }
        }
        public Plan Plan
        {
            get {  return GetResource<Plan>("plan"); }
        }
        public Addon Addon
        {
            get {  return GetResource<Addon>("addon"); }
        }
        public Coupon Coupon
        {
            get {  return GetResource<Coupon>("coupon"); }
        }
        public CouponSet CouponSet
        {
            get {  return GetResource<CouponSet>("coupon_set"); }
        }
        public CouponCode CouponCode
        {
            get {  return GetResource<CouponCode>("coupon_code"); }
        }
        public Address Address
        {
            get {  return GetResource<Address>("address"); }
        }
        public Usage Usage
        {
            get {  return GetResource<Usage>("usage"); }
        }
        public Event Event
        {
            get {  return GetResource<Event>("event"); }
        }
        public Comment Comment
        {
            get {  return GetResource<Comment>("comment"); }
        }
        public Download Download
        {
            get {  return GetResource<Download>("download"); }
        }
        public PortalSession PortalSession
        {
            get {  return GetResource<PortalSession>("portal_session"); }
        }
        public SiteMigrationDetail SiteMigrationDetail
        {
            get {  return GetResource<SiteMigrationDetail>("site_migration_detail"); }
        }
        public ResourceMigration ResourceMigration
        {
            get {  return GetResource<ResourceMigration>("resource_migration"); }
        }
        public TimeMachine TimeMachine
        {
            get {  return GetResource<TimeMachine>("time_machine"); }
        }
        public Export Export
        {
            get {  return GetResource<Export>("export"); }
        }
        public PaymentIntent PaymentIntent
        {
            get {  return GetResource<PaymentIntent>("payment_intent"); }
        }
        public GatewayErrorDetail GatewayErrorDetail
        {
            get {  return GetResource<GatewayErrorDetail>("gateway_error_detail"); }
        }
        public ItemFamily ItemFamily
        {
            get {  return GetResource<ItemFamily>("item_family"); }
        }
        public Item Item
        {
            get {  return GetResource<Item>("item"); }
        }
        public PriceVariant PriceVariant
        {
            get {  return GetResource<PriceVariant>("price_variant"); }
        }
        public ChargeBee.Models.Attribute Attribute
        {
            get {  return GetResource<ChargeBee.Models.Attribute>("attribute"); }
        }
        public ItemPrice ItemPrice
        {
            get {  return GetResource<ItemPrice>("item_price"); }
        }
        public AttachedItem AttachedItem
        {
            get {  return GetResource<AttachedItem>("attached_item"); }
        }
        public DifferentialPrice DifferentialPrice
        {
            get {  return GetResource<DifferentialPrice>("differential_price"); }
        }
        public PriceRamp PriceRamp
        {
            get {  return GetResource<PriceRamp>("price_ramp"); }
        }
        public RampInterval RampInterval
        {
            get {  return GetResource<RampInterval>("ramp_interval"); }
        }
        public Configuration Configuration
        {
            get {  return GetResource<Configuration>("configuration"); }
        }
        public Feature Feature
        {
            get {  return GetResource<Feature>("feature"); }
        }
        public ImpactedSubscription ImpactedSubscription
        {
            get {  return GetResource<ImpactedSubscription>("impacted_subscription"); }
        }
        public ImpactedItem ImpactedItem
        {
            get {  return GetResource<ImpactedItem>("impacted_item"); }
        }
        public ImpactedItemPrice ImpactedItemPrice
        {
            get {  return GetResource<ImpactedItemPrice>("impacted_item_price"); }
        }
        public Metadata Metadata
        {
            get {  return GetResource<Metadata>("metadata"); }
        }
        public CreditUnit CreditUnit
        {
            get {  return GetResource<CreditUnit>("credit_unit"); }
        }
        public SubscriptionEntitlement SubscriptionEntitlement
        {
            get {  return GetResource<SubscriptionEntitlement>("subscription_entitlement"); }
        }
        public CustomerEntitlement CustomerEntitlement
        {
            get {  return GetResource<CustomerEntitlement>("customer_entitlement"); }
        }
        public ItemEntitlement ItemEntitlement
        {
            get {  return GetResource<ItemEntitlement>("item_entitlement"); }
        }
        public Entitlement Entitlement
        {
            get {  return GetResource<Entitlement>("entitlement"); }
        }
        public InAppSubscription InAppSubscription
        {
            get {  return GetResource<InAppSubscription>("in_app_subscription"); }
        }
        public EntitlementOverride EntitlementOverride
        {
            get {  return GetResource<EntitlementOverride>("entitlement_override"); }
        }
        public BusinessEntity BusinessEntity
        {
            get {  return GetResource<BusinessEntity>("business_entity"); }
        }
        public Purchase Purchase
        {
            get {  return GetResource<Purchase>("purchase"); }
        }
        public PaymentVoucher PaymentVoucher
        {
            get {  return GetResource<PaymentVoucher>("payment_voucher"); }
        }
        public OrganizationDetail OrganizationDetail
        {
            get {  return GetResource<OrganizationDetail>("organization_detail"); }
        }
        public Preference Preference
        {
            get {  return GetResource<Preference>("preference"); }
        }
        public PreferenceDefinition PreferenceDefinition
        {
            get {  return GetResource<PreferenceDefinition>("preference_definition"); }
        }
        public Currency Currency
        {
            get {  return GetResource<Currency>("currency"); }
        }
        public Ramp Ramp
        {
            get {  return GetResource<Ramp>("ramp"); }
        }
        public PaymentScheduleScheme PaymentScheduleScheme
        {
            get {  return GetResource<PaymentScheduleScheme>("payment_schedule_scheme"); }
        }
        public PricingPageSession PricingPageSession
        {
            get {  return GetResource<PricingPageSession>("pricing_page_session"); }
        }
        public OmnichannelSubscriptionItemScheduledChange OmnichannelSubscriptionItemScheduledChange
        {
            get {  return GetResource<OmnichannelSubscriptionItemScheduledChange>("omnichannel_subscription_item_scheduled_change"); }
        }
        public OmnichannelSubscriptionItemMetric OmnichannelSubscriptionItemMetric
        {
            get {  return GetResource<OmnichannelSubscriptionItemMetric>("omnichannel_subscription_item_metric"); }
        }
        public OmnichannelSubscription OmnichannelSubscription
        {
            get {  return GetResource<OmnichannelSubscription>("omnichannel_subscription"); }
        }
        public OmnichannelTransaction OmnichannelTransaction
        {
            get {  return GetResource<OmnichannelTransaction>("omnichannel_transaction"); }
        }
        public OmnichannelSubscriptionItem OmnichannelSubscriptionItem
        {
            get {  return GetResource<OmnichannelSubscriptionItem>("omnichannel_subscription_item"); }
        }
        public RecordedPurchase RecordedPurchase
        {
            get {  return GetResource<RecordedPurchase>("recorded_purchase"); }
        }
        public OmnichannelOneTimeOrder OmnichannelOneTimeOrder
        {
            get {  return GetResource<OmnichannelOneTimeOrder>("omnichannel_one_time_order"); }
        }
        public OmnichannelOneTimeOrderItem OmnichannelOneTimeOrderItem
        {
            get {  return GetResource<OmnichannelOneTimeOrderItem>("omnichannel_one_time_order_item"); }
        }
        public Rule Rule
        {
            get {  return GetResource<Rule>("rule"); }
        }
        public RetrySegment RetrySegment
        {
            get {  return GetResource<RetrySegment>("retry_segment"); }
        }
        public InvoiceRetryContext InvoiceRetryContext
        {
            get {  return GetResource<InvoiceRetryContext>("invoice_retry_context"); }
        }
        public Meter Meter
        {
            get {  return GetResource<Meter>("meter"); }
        }
        public GroupByAttribute GroupByAttribute
        {
            get {  return GetResource<GroupByAttribute>("group_by_attribute"); }
        }
        public GroupByRecommendation GroupByRecommendation
        {
            get {  return GetResource<GroupByRecommendation>("group_by_recommendation"); }
        }
        public UsageEvent UsageEvent
        {
            get {  return GetResource<UsageEvent>("usage_event"); }
        }
        public MeteredFeature MeteredFeature
        {
            get {  return GetResource<MeteredFeature>("metered_feature"); }
        }
        public MeterConfiguration MeterConfiguration
        {
            get {  return GetResource<MeterConfiguration>("meter_configuration"); }
        }
        public CustomDataSchema CustomDataSchema
        {
            get {  return GetResource<CustomDataSchema>("custom_data_schema"); }
        }
        public CustomData CustomData
        {
            get {  return GetResource<CustomData>("custom_data"); }
        }
        public UsageFile UsageFile
        {
            get {  return GetResource<UsageFile>("usage_file"); }
        }
        public Einvoice Einvoice
        {
            get {  return GetResource<Einvoice>("einvoice"); }
        }
        public PersonalizedOffer PersonalizedOffer
        {
            get {  return GetResource<PersonalizedOffer>("personalized_offer"); }
        }
        public Brand Brand
        {
            get {  return GetResource<Brand>("brand"); }
        }
        public OfferFulfillment OfferFulfillment
        {
            get {  return GetResource<OfferFulfillment>("offer_fulfillment"); }
        }
        public OfferEvent OfferEvent
        {
            get {  return GetResource<OfferEvent>("offer_event"); }
        }
        public WebhookEndpoint WebhookEndpoint
        {
            get {  return GetResource<WebhookEndpoint>("webhook_endpoint"); }
        }
        public BusinessRule BusinessRule
        {
            get {  return GetResource<BusinessRule>("business_rule"); }
        }
        public ApplyRule ApplyRule
        {
            get {  return GetResource<ApplyRule>("apply_rule"); }
        }
        public AppliedRule AppliedRule
        {
            get {  return GetResource<AppliedRule>("applied_rule"); }
        }
        public BusinessRuleset BusinessRuleset
        {
            get {  return GetResource<BusinessRuleset>("business_ruleset"); }
        }
        public BusinessRulesetRule BusinessRulesetRule
        {
            get {  return GetResource<BusinessRulesetRule>("business_ruleset_rule"); }
        }
        public DraftRequest DraftRequest
        {
            get {  return GetResource<DraftRequest>("draft_request"); }
        }
        public Citation Citation
        {
            get {  return GetResource<Citation>("citation"); }
        }
        public Execution Execution
        {
            get {  return GetResource<Execution>("execution"); }
        }
        public UsageSummary UsageSummary
        {
            get {  return GetResource<UsageSummary>("usage_summary"); }
        }
        public UsageCharge UsageCharge
        {
            get {  return GetResource<UsageCharge>("usage_charge"); }
        }
        public Alert Alert
        {
            get {  return GetResource<Alert>("alert"); }
        }
        public FilterCondition FilterCondition
        {
            get {  return GetResource<FilterCondition>("filter_condition"); }
        }
        public AlertStatus AlertStatus
        {
            get {  return GetResource<AlertStatus>("alert_status"); }
        }
        public CollectionsPaymentPromise CollectionsPaymentPromise
        {
            get {  return GetResource<CollectionsPaymentPromise>("collections_payment_promise"); }
        }
        public CollectionsDispute CollectionsDispute
        {
            get {  return GetResource<CollectionsDispute>("collections_dispute"); }
        }
        public CollectionsReminderSequence CollectionsReminderSequence
        {
            get {  return GetResource<CollectionsReminderSequence>("collections_reminder_sequence"); }
        }
        public EmailConversation EmailConversation
        {
            get {  return GetResource<EmailConversation>("email_conversation"); }
        }
        public EmailMessage EmailMessage
        {
            get {  return GetResource<EmailMessage>("email_message"); }
        }
        public PrivateNote PrivateNote
        {
            get {  return GetResource<PrivateNote>("private_note"); }
        }
        public EmailAttachment EmailAttachment
        {
            get {  return GetResource<EmailAttachment>("email_attachment"); }
        }
        public CreditRate CreditRate
        {
            get {  return GetResource<CreditRate>("credit_rate"); }
        }
        public CreditRateOverride CreditRateOverride
        {
            get {  return GetResource<CreditRateOverride>("credit_rate_override"); }
        }
        public SubscriptionCreditRate SubscriptionCreditRate
        {
            get {  return GetResource<SubscriptionCreditRate>("subscription_credit_rate"); }
        }
        public LedgerAccountBalance LedgerAccountBalance
        {
            get {  return GetResource<LedgerAccountBalance>("ledger_account_balance"); }
        }
        public LedgerOperation LedgerOperation
        {
            get {  return GetResource<LedgerOperation>("ledger_operation"); }
        }
        public BillingMetadata BillingMetadata
        {
            get {  return GetResource<BillingMetadata>("billing_metadata"); }
        }
        public GrantBlock GrantBlock
        {
            get {  return GetResource<GrantBlock>("grant_block"); }
        }
        public LedgerEntry LedgerEntry
        {
            get {  return GetResource<LedgerEntry>("ledger_entry"); }
        }
        public PromotionalGrant PromotionalGrant
        {
            get {  return GetResource<PromotionalGrant>("promotional_grant"); }
        }
        public ImpactedCustomer ImpactedCustomer
        {
            get {  return GetResource<ImpactedCustomer>("impacted_customer"); }
        }
        public SubscriptionEntitlementsUpdatedDetail SubscriptionEntitlementsUpdatedDetail
        {
            get {  return GetResource<SubscriptionEntitlementsUpdatedDetail>("subscription_entitlements_updated_detail"); }
        }
        public SubscriptionEntitlementsCreatedDetail SubscriptionEntitlementsCreatedDetail
        {
            get {  return GetResource<SubscriptionEntitlementsCreatedDetail>("subscription_entitlements_created_detail"); }
        }

        public List<AdvanceInvoiceSchedule> AdvanceInvoiceSchedules
        {
            get {  return (List<AdvanceInvoiceSchedule>)GetResourceList<AdvanceInvoiceSchedule>("advance_invoice_schedules", "advance_invoice_schedule"); }
        }

        public List<Hierarchy> Hierarchies
        {
            get {  return (List<Hierarchy>)GetResourceList<Hierarchy>("hierarchies", "hierarchy"); }
        }

        public List<EmailLog> EmailLogs
        {
            get {  return (List<EmailLog>)GetResourceList<EmailLog>("email_logs", "email_log"); }
        }

        public List<Invoice> Invoices
        {
            get {  return (List<Invoice>)GetResourceList<Invoice>("invoices", "invoice"); }
        }

        public List<PaymentSchedule> PaymentSchedules
        {
            get {  return (List<PaymentSchedule>)GetResourceList<PaymentSchedule>("payment_schedules", "payment_schedule"); }
        }

        public List<CreditNote> CreditNotes
        {
            get {  return (List<CreditNote>)GetResourceList<CreditNote>("credit_notes", "credit_note"); }
        }

        public List<UnbilledCharge> UnbilledCharges
        {
            get {  return (List<UnbilledCharge>)GetResourceList<UnbilledCharge>("unbilled_charges", "unbilled_charge"); }
        }

        public List<Download> Downloads
        {
            get {  return (List<Download>)GetResourceList<Download>("downloads", "download"); }
        }

        public List<Configuration> Configurations
        {
            get {  return (List<Configuration>)GetResourceList<Configuration>("configurations", "configuration"); }
        }

        public List<InAppSubscription> InAppSubscriptions
        {
            get {  return (List<InAppSubscription>)GetResourceList<InAppSubscription>("in_app_subscriptions", "in_app_subscription"); }
        }

        public List<PersonalizedOffer> PersonalizedOffers
        {
            get {  return (List<PersonalizedOffer>)GetResourceList<PersonalizedOffer>("personalized_offers", "personalized_offer"); }
        }

        public List<CollectionsPaymentPromise> CollectionsPaymentPromises
        {
            get {  return (List<CollectionsPaymentPromise>)GetResourceList<CollectionsPaymentPromise>("collections_payment_promises", "collections_payment_promise"); }
        }

        public List<LedgerOperation> LedgerOperations
        {
            get {  return (List<LedgerOperation>)GetResourceList<LedgerOperation>("ledger_operations", "ledger_operation"); }
        }

        public List<GrantBlock> GrantBlocks
        {
            get {  return (List<GrantBlock>)GetResourceList<GrantBlock>("grant_blocks", "grant_block"); }
        }

        public List<LedgerEntry> LedgerEntries
        {
            get {  return (List<LedgerEntry>)GetResourceList<LedgerEntry>("ledger_entries", "ledger_entry"); }
        }


        private List<T> GetResourceList<T>(string property, string propertySingularName) where T : Resource, new()
        {
            List<T> list = new List<T> ();
            JArray jArr = (JArray)m_jobj.SelectToken (property);
            if (jArr != null) {
                foreach (JToken jObj in jArr.Children()) {
                    T t = new T();
                    t.JObj = jObj;
                    list.Add(t);
                }
            }
            return list;
        }

        private T GetResource<T>(string property) where T : Resource, new()
        {
            if (m_jobj == null)
                return default(T);

            JToken jobj = m_jobj[property];
            if (jobj != null)
            {
                T t = new T();
                t.JObj = jobj;
                return t;
            }
            else
            {
                return default(T);
            }
        }
    }
}
