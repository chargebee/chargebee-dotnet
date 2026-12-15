using System.ComponentModel;
using System.Runtime.Serialization;

namespace ChargeBee.Models.Enums
{
    public enum PreferenceGroupEnum
    {

        [EnumMember(Value = "Unknown Enum")]
        UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
                dotnet-client version incompatibility. We suggest you to upgrade to the latest version */

        [EnumMember(Value = "unbilled_charges")]
         UnbilledCharges,

        [EnumMember(Value = "update_subscriptions")]
         UpdateSubscriptions,

        [EnumMember(Value = "backdating_subscriptions_and_invoices")]
         BackdatingSubscriptionsAndInvoices,

        [EnumMember(Value = "subscription_reactivation")]
         SubscriptionReactivation,

        [EnumMember(Value = "trial_end_actions")]
         TrialEndActions,

        [EnumMember(Value = "flexible_monthly_recurring_revenue")]
         FlexibleMonthlyRecurringRevenue,

        [EnumMember(Value = "pause_subscription")]
         PauseSubscription,

        [EnumMember(Value = "sub_cancelation")]
         SubCancelation,

        [EnumMember(Value = "gift_subscription")]
         GiftSubscription,

        [EnumMember(Value = "account_hierarchy")]
         AccountHierarchy,

        [EnumMember(Value = "billing_coupon_preferences")]
         BillingCouponPreferences,

        [EnumMember(Value = "price_override")]
         PriceOverride,

        [EnumMember(Value = "contract_terms")]
         ContractTerms,

        [EnumMember(Value = "consolidated_invoicing")]
         ConsolidatedInvoicing,

        [EnumMember(Value = "advanced_invoices")]
         AdvancedInvoices,

        [EnumMember(Value = "auto_adjust_low_amount_due_invoices")]
         AutoAdjustLowAmountDueInvoices,

    }
}