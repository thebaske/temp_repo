using System.Collections;
using System.Collections.Generic;
using Tabtale.TTPlugins.UnityIAPWrapper;
using UnityEngine;
#if UIAP_INSTALLED
using  SubscriptionInfo = UnityEngine.Purchasing.SubscriptionInfo;
#endif
namespace Tabtale.TTPlugins.UnityIAPWrapper
{
#if UNITY_IAP
    // Create alias for existing Unity purchasing classes
    using TTPIDs = UnityEngine.Purchasing.IDs;
    using TTPConfigurationBuilder = UnityEngine.Purchasing.ConfigurationBuilder;
#else 
    // Stub classes
    public class TTPIDs : IEnumerable<KeyValuePair<string, string>>, IEnumerable
    {
        private Dictionary<string, string> m_Dic = new Dictionary<string, string>();
        
        public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
        {
            return (IEnumerator<KeyValuePair<string, string>>) this.m_Dic.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return (IEnumerator) this.m_Dic.GetEnumerator();
        }

        public void Add(string iapId, string storeName)
        {
            m_Dic[iapId] = storeName;
        }
    }
    
    public abstract class TTPConfigurationBuilder
    {
        private static TTPConfigurationBuilder _instance;
        private TTPIStoreConfiguration mStoreConfigurator;
        
        public static TTPConfigurationBuilder Instance(TTPAbstractPurchasingModule purchasingModule)
        {
            return _instance;
        }
        
        public HashSet<TTPIProductDefinition> products { get; } = new HashSet<TTPIProductDefinition>();

        public abstract void AddProduct(string iapId, TTPIProductType productType, TTPIDs ds);

        public abstract void AddProduct(string iapId, TTPIProductType productType);

        public T Configure<T>() where T : TTPIStoreConfiguration
        {
            return (T)mStoreConfigurator;
        }
    }

    public class TTPAppleInAppPurchaseReceipt
    {
        public string transactionID { get; set; }
        public string originalTransactionIdentifier { get; set; }
        public string productID { get; set; }
    }

    public class TTPAppleReceipt
    {
        public IEnumerable<TTPAppleInAppPurchaseReceipt> inAppPurchaseReceipts { get; set; }
    }

    public class TTPAppleValidator
    {
        public TTPAppleValidator(byte[] data)
        {
            
        }

        public TTPAppleReceipt Validate(byte[] receiptData)
        {
            return new TTPAppleReceipt();
        }
    }

    public class TTPAppleTangle
    {
        public static byte[] Data()
        {
            return null;
        }
    }

    public class TTPSubscriptionManager
    {
        public TTPSubscriptionManager(TTPIProduct item, string introJson)
        {
            
        }

        public SubscriptionInfo getSubscriptionInfo()
        {
            return null;
        }
    }
#endif
    public interface TTPIAppleConfiguration : TTPIStoreConfiguration
    {
        void SetPublicKey(string googlePublicKey);
        string appReceipt { get; set; }
    }

    public interface TTPIAmazonConfiguration : TTPIStoreConfiguration
    {
        void WriteSandboxJSON(HashSet<TTPIProductDefinition> products);
    }

    public interface TTPIStoreConfiguration
    {
        
    }
    
    public interface TTPIStoreExtension { }
    
    /// <summary>
    /// Access Amazon store specific functionality.
    /// </summary>
    public interface TTPIAmazonExtensions : TTPIStoreExtension
    {
        /// <summary>
        /// Gets the current Amazon user ID (for other Amazon services).
        /// </summary>
        string amazonUserId { get; }

        /// <summary>
        /// Amazon makes it possible to notify them of a product that cannot be fulfilled.
        ///
        /// This method calls Amazon's notifyFulfillment(transactionID, FulfillmentResult.UNAVAILABLE);
        /// https://developer.amazon.com/public/apis/earn/in-app-purchasing/docs-v2/implementing-iap-2.0
        /// </summary>
        /// <param name="transactionID">Products transaction id</param>
        void NotifyUnableToFulfillUnavailableProduct(string transactionID);
    }

    /// <summary>
    /// Class for constants referencing GooglePlay
    /// </summary>
    public class TTPGooglePlay
    {
        /// <summary>
        /// Constant used for Mapping the store with GooglePlay
        /// </summary>
        public const string Name = "GooglePlay";
    }
    
    /// <summary>
    /// Class containing store information for iOS and tvOS builds.
    /// </summary>
    public class TTPAppleAppStore
    {
        /// <summary>
        /// The name of the store used for iOS and tvOS builds.
        /// </summary>
        public const string Name = "AppleAppStore";
    }

    /// <summary>
    /// Class for constants referencing Amazon
    /// </summary>
    public class TTPAmazonApps
    {
        /// <summary>
        /// Constant used for Mapping the store with Amazon
        /// </summary>
        public const string Name = "AmazonApps";
    }
    
    /// <summary>
    /// Class containing store information for MacOS builds.
    /// </summary>
    public class TTPMacAppStore
    {
        /// <summary>
        /// The name of the store used for MacOS builds.
        /// </summary>
        public const string Name = "MacAppStore";
    }
    
}

