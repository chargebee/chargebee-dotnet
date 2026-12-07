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

    }
}