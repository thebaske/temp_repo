using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UIAP_INSTALLED
using TTPIStoreController = UnityEngine.Purchasing.IStoreController;
#endif
namespace Tabtale.TTPlugins.UnityIAPWrapper
{
    public interface TTPIStoreListener
    {
        void OnInitialized(TTPIStoreController controller, TTPIExtensionProvider extensions);
        void OnInitializeFailed(TTPIInitializationFailureReason error);
        void OnPurchaseFailed(TTPIProduct product, TTPIPurchaseFailureReason purchaseFailureReason);
        TTPIPurchaseProcessingResult ProcessPurchase(TTPIPurchaseEventArgs e);
    }

    public interface TTPIDetailedStoreListener : TTPIStoreListener
    {
        /// <summary>
        /// A purchase failed with a detailed Failure Description.
        /// PurchaseFailureDescription contains : productId, PurchaseFailureReason and an error message
        /// </summary>
        /// <param name="product"> The product that was attempted to be purchased. </param>
        /// <param name="failureDescription"> The Purchase Failure Description. </param>
        void OnPurchaseFailed(TTPIProduct product, TTPPurchaseFailureDescription failureDescription);
    }

    /// <summary>
    /// Represents a failed purchase as described
    /// by a purchasing service.
    /// </summary>
    public class TTPPurchaseFailureDescription
    {
        /// <summary>
        /// The store specific product ID.
        /// </summary>
        public string productId { get; private set; }
        
        /// <summary>
        /// The message containing details about the failed purchase.
        /// </summary>
        public string message { get; private set; }
    }

    public abstract class TTPStandardPurchasingModule : TTPAbstractPurchasingModule
    {
        public TTPFakeStoreUIMode useFakeStoreUIMode { get; set; }

        public static TTPAbstractPurchasingModule Instance()
        {
            return null;
        }

        public static TTPAbstractPurchasingModule Instance(TTPIAppStore appStore)
        {
            return null;
        }
    }

    public enum TTPIAppStore
    {
        NotSpecified, GooglePlay, AmazonAppStore, UDP, MacAppStore, AppleAppStore, WinRT, fake
    }

    public enum TTPIPurchaseProcessingResult
    {
        Complete, Pending
    }

    public enum TTPIPurchaseFailureReason
    {
        PurchasingUnavailable, 
        ExistingPurchasePending, 
        ProductUnavailable, 
        SignatureInvalid, 
        UserCancelled, 
        PaymentDeclined, 
        DuplicateTransaction, 
        Unknown
    }

    public enum TTPIInitializationFailureReason
    {
        PurchasingUnavailable, NoProductsAvailable, AppNotKnown
    }
}

