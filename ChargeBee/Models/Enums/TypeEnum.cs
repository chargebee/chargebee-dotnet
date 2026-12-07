using System.ComponentModel;
using System.Runtime.Serialization;

namespace ChargeBee.Models.Enums
{
    public enum TypeEnum
    {

        [EnumMember(Value = "Unknown Enum")]
        UnKnown, /*Indicates unexpected value for this enum. You can get this when there is a
                dotnet-client version incompatibility. We suggest you to upgrade to the latest version */

        [EnumMember(Value = "card")]
         Card,

        [EnumMember(Value = "paypal_express_checkout")]
         PaypalExpressCheckout,

        [EnumMember(Value = "amazon_payments")]
         AmazonPayments,

        [EnumMember(Value = "direct_debit")]
         DirectDebit,

        [EnumMember(Value = "generic")]
         Generic,

        [EnumMember(Value = "alipay")]
         Alipay,

        [EnumMember(Value = "unionpay")]
         Unionpay,

        [EnumMember(Value = "apple_pay")]
         ApplePay,

        [EnumMember(Value = "wechat_pay")]
         WechatPay,

        [EnumMember(Value = "ideal")]
         Ideal,

        [EnumMember(Value = "google_pay")]
         GooglePay,

        [EnumMember(Value = "sofort")]
         Sofort,

        [EnumMember(Value = "bancontact")]
         Bancontact,

        [EnumMember(Value = "giropay")]
         Giropay,

        [EnumMember(Value = "dotpay")]
         Dotpay,

        [EnumMember(Value = "upi")]
         Upi,

        [EnumMember(Value = "netbanking_emandates")]
         NetbankingEmandates,

        [EnumMember(Value = "venmo")]
         Venmo,

        [EnumMember(Value = "pay_to")]
         PayTo,

        [EnumMember(Value = "faster_payments")]
         FasterPayments,

        [EnumMember(Value = "sepa_instant_transfer")]
         SepaInstantTransfer,

        [EnumMember(Value = "automated_bank_transfer")]
         AutomatedBankTransfer,

        [EnumMember(Value = "klarna_pay_now")]
         KlarnaPayNow,

        [EnumMember(Value = "online_banking_poland")]
         OnlineBankingPoland,

        [EnumMember(Value = "payconiq_by_bancontact")]
         PayconiqByBancontact,

        [EnumMember(Value = "electronic_payment_standard")]
         ElectronicPaymentStandard,

        [EnumMember(Value = "kbc_payment_button")]
         KbcPaymentButton,

        [EnumMember(Value = "pay_by_bank")]
         PayByBank,

        [EnumMember(Value = "trustly")]
         Trustly,

        [EnumMember(Value = "stablecoin")]
         Stablecoin,

        [EnumMember(Value = "kakao_pay")]
         KakaoPay,

        [EnumMember(Value = "naver_pay")]
         NaverPay,

        [EnumMember(Value = "revolut_pay")]
         RevolutPay,

        [EnumMember(Value = "cash_app_pay")]
         CashAppPay,

        [EnumMember(Value = "twint")]
         Twint,

        [EnumMember(Value = "go_pay")]
         GoPay,

        [EnumMember(Value = "grab_pay")]
         GrabPay,

        [EnumMember(Value = "pay_co")]
         PayCo,

        [EnumMember(Value = "after_pay")]
         AfterPay,

        [EnumMember(Value = "swish")]
         Swish,

        [EnumMember(Value = "payme")]
         Payme,

        [EnumMember(Value = "pix")]
         Pix,

        [EnumMember(Value = "klarna")]
         Klarna,

        [EnumMember(Value = "alipay_hk")]
         AlipayHk,

        [EnumMember(Value = "paypay")]
         Paypay,

        [EnumMember(Value = "gcash")]
         Gcash,

        [EnumMember(Value = "south_korean_cards")]
         SouthKoreanCards,

        [EnumMember(Value = "paynow")]
         Paynow,

        [EnumMember(Value = "bizum")]
         Bizum,

        [EnumMember(Value = "promptpay")]
         Promptpay,

        [EnumMember(Value = "dana")]
         Dana,

        [EnumMember(Value = "touch_n_go")]
         TouchNGo,

        [EnumMember(Value = "tamara")]
         Tamara,

        [EnumMember(Value = "qpay")]
         Qpay,

        [EnumMember(Value = "ovo")]
         Ovo,

        [EnumMember(Value = "momo")]
         Momo,

        [EnumMember(Value = "mercado_pago")]
         MercadoPago,

        [EnumMember(Value = "nequi")]
         Nequi,

        [EnumMember(Value = "nupay")]
         Nupay,

        [EnumMember(Value = "picpay")]
         Picpay,

        [EnumMember(Value = "thai_qr")]
         ThaiQr,

        [EnumMember(Value = "blik")]
         Blik,

        [EnumMember(Value = "fpx")]
         Fpx,

        [EnumMember(Value = "wero")]
         Wero,

        [EnumMember(Value = "p24")]
         P24,

        [EnumMember(Value = "affirm_pay")]
         AffirmPay,

        [EnumMember(Value = "rakuten_pay")]
         RakutenPay,

        [EnumMember(Value = "boolean")]
         Boolean,

        [EnumMember(Value = "string")]
         String,

        [EnumMember(Value = "numeric")]
         Numeric,

        [EnumMember(Value = "timestamp")]
         Timestamp,

        [EnumMember(Value = "date")]
         Date,

        [EnumMember(Value = "list")]
         List,

        [EnumMember(Value = "free_trial")]
         FreeTrial,

        [EnumMember(Value = "pay_up_front")]
         PayUpFront,

        [EnumMember(Value = "pay_as_you_go")]
         PayAsYouGo,

        [EnumMember(Value = "simple")]
         Simple,

        [EnumMember(Value = "compound")]
         Compound,

        [EnumMember(Value = "usage_exceeded")]
         UsageExceeded,

        [EnumMember(Value = "spend_exceeded")]
         SpendExceeded,

        [EnumMember(Value = "credit_balance_dropped")]
         CreditBalanceDropped,

        [EnumMember(Value = "credit")]
         Credit,

        [EnumMember(Value = "debit")]
         Debit,

        [EnumMember(Value = "hold")]
         Hold,

        [EnumMember(Value = "unhold")]
         Unhold,

    }
}