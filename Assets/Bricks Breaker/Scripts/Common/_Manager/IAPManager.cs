using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using System.Collections;

public class IAPManager : MonoBehaviour, IDetailedStoreListener
{
    public static IAPManager Instance { get; private set; }

    // ID товаров из Google Play Console
    private const string PRODUCT_GEM_30 = "gem__30";      // 30 гемов
    private const string PRODUCT_GEM_80 = "gem__80";      // 80 гемов
    private const string PRODUCT_GEM_170 = "gem_170";     // 170 гемов
    private const string PRODUCT_GEM_360 = "gem_360";     // 360 гемов
    private const string PRODUCT_GEM_950 = "gem_950";     // 950 гемов
    private const string PRODUCT_GEM_2000 = "gem_2000";   // 2000 гемов

    private static IStoreController _storeController;
    private static IExtensionProvider _extensionProvider;

    // Флаг для отслеживания состояния покупки
    private bool isPurchasing = false;
    private float _lastStatusLogTime = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Debug.Log("🚀 IAPManager Start - начинаем инициализацию...");
        Debug.Log($"📱 Устройство: {SystemInfo.deviceModel}");
        Debug.Log($"🌐 Интернет: {Application.internetReachability}");
        
        // Принудительная инициализация с задержкой
        Invoke(nameof(ForceInitializeIAP), 2f);
    }

    private void ForceInitializeIAP()
    {
        Debug.Log("🔍 ForceInitializeIAP вызван");
        
        if (IsInitialized())
        {
            Debug.Log("✅ IAP уже инициализирован");
            return;
        }
        
        Debug.Log("🔧 Создаем ConfigurationBuilder...");
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        
        if (builder == null)
        {
            Debug.LogError("❌ Не удалось создать ConfigurationBuilder!");
            return;
        }
        
        Debug.Log("📦 Добавляем товары в билдер:");
        
        // Добавляем товары
        builder.AddProduct(PRODUCT_GEM_30, ProductType.Consumable);
        Debug.Log($"   - {PRODUCT_GEM_30}");
        builder.AddProduct(PRODUCT_GEM_80, ProductType.Consumable);
        Debug.Log($"   - {PRODUCT_GEM_80}");
        builder.AddProduct(PRODUCT_GEM_170, ProductType.Consumable);
        Debug.Log($"   - {PRODUCT_GEM_170}");
        builder.AddProduct(PRODUCT_GEM_360, ProductType.Consumable);
        Debug.Log($"   - {PRODUCT_GEM_360}");
        builder.AddProduct(PRODUCT_GEM_950, ProductType.Consumable);
        Debug.Log($"   - {PRODUCT_GEM_950}");
        builder.AddProduct(PRODUCT_GEM_2000, ProductType.Consumable);
        Debug.Log($"   - {PRODUCT_GEM_2000}");
        
        Debug.Log("🚀 Вызываем UnityPurchasing.Initialize...");
        
        try
        {
            UnityPurchasing.Initialize(this, builder);
            Debug.Log("✅ UnityPurchasing.Initialize вызван успешно");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Ошибка при вызове Initialize: {e.Message}\n{e.StackTrace}");
        }
    }

    private void Update()
    {
        // Логируем статус каждые 10 секунд
        if (Time.time - _lastStatusLogTime > 10f)
        {
            _lastStatusLogTime = Time.time;
            Debug.Log($"📊 IAP Status - Time: {Time.time:F1}s, Initialized: {IsInitialized()}");
            
            if (_storeController != null)
            {
                Debug.Log($"📊 Products loaded: {_storeController.products.all.Length}");
            }
            else
            {
                Debug.Log("📊 _storeController = NULL");
            }
        }
    }

    private bool IsInitialized()
    {
        return _storeController != null && _extensionProvider != null;
    }

    // ============== МЕТОДЫ ДЛЯ ПОКУПКИ ==============

    public void BuyProduct(string productId)
    {
        if (isPurchasing)
        {
            Debug.Log("⏳ Покупка уже выполняется...");
            ShowMessage("Purchase in progress...", 1f);
            return;
        }

        if (!IsInitialized())
        {
            Debug.LogError("❌ IAP не инициализирован!");
            ShowMessage("Store not initialized. Please try again.", 2f);
            
            // Уведомляем PanelShop об ошибке
            if (PanelShop.Instance != null)
            {
                PanelShop.Instance.OnPurchaseFailed(productId, "Not initialized");
            }
            return;
        }

        Product product = _storeController.products.WithID(productId);

        if (product != null && product.availableToPurchase)
        {
            Debug.Log($"🛒 Покупка: {product.definition.id}");
            isPurchasing = true;
            _storeController.InitiatePurchase(product);
        }
        else
        {
            Debug.LogError($"❌ Товар {productId} недоступен для покупки");
            ShowMessage("Product not available", 2f);
            
            // Уведомляем PanelShop об ошибке
            if (PanelShop.Instance != null)
            {
                PanelShop.Instance.OnPurchaseFailed(productId, "Not available");
            }
        }
    }

    // Методы-обертки для каждого товара
    public void BuyGem30() => BuyProduct(PRODUCT_GEM_30);
    public void BuyGem80() => BuyProduct(PRODUCT_GEM_80);
    public void BuyGem170() => BuyProduct(PRODUCT_GEM_170);
    public void BuyGem360() => BuyProduct(PRODUCT_GEM_360);
    public void BuyGem950() => BuyProduct(PRODUCT_GEM_950);
    public void BuyGem2000() => BuyProduct(PRODUCT_GEM_2000);

    // ============== ОБРАБОТЧИКИ СОБЫТИЙ IAP ==============

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        _storeController = controller;
        _extensionProvider = extensions;
        Debug.Log("✅ IAP успешно инициализирован!");
        
        // Выводим в консоль все доступные товары
        foreach (var product in _storeController.products.all)
        {
            Debug.Log($"📦 Товар: {product.definition.id}, Цена: {product.metadata?.localizedPriceString ?? "N/A"}, Доступен: {product.availableToPurchase}");
        }
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogError($"❌ Ошибка инициализации IAP: {error}");
        StartCoroutine(RetryInitialization());
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.LogError($"❌ Ошибка инициализации IAP: {error}. {message}");
        StartCoroutine(RetryInitialization());
    }

    private IEnumerator RetryInitialization()
    {
        yield return new WaitForSeconds(5f);
        ForceInitializeIAP();
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        string productId = args.purchasedProduct.definition.id;
        Debug.Log($"💰 Обработка покупки: {productId}");

        // Определяем количество гемов и начисляем
        int gemAmount = GetGemAmount(productId);
        
        if (gemAmount > 0)
        {
            Debug.Log($"🎁 Выдаем {gemAmount} гемов");
            GameData.Gem += gemAmount;
            
            // Обновляем UI
            if (PlayManager.Instance != null && PlayManager.Instance.commonUI != null)
            {
                PlayManager.Instance.commonUI._CoinGem.SetGem();
                PlayManager.Instance.commonUI.SetToast($"+{gemAmount} Gems!", 2f);
            }
            
            // Проигрываем звук
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayEffect(SoundList.sound_common_sfx_get_skinmp3);
            }

            // Показываем эффект получения
            if (PanelShop.Instance != null)
            {
                PanelShop.Instance.ShowGetEffect(productId);
            }
        }
        else
        {
            Debug.LogError($"❌ Неизвестный productId: {productId}");
        }

        // Сбрасываем флаг покупки
        isPurchasing = false;

        return PurchaseProcessingResult.Complete;
    }

    private int GetGemAmount(string productId)
    {
        switch (productId)
        {
            case "gem__30": return 30;
            case "gem__80": return 80;
            case "gem_170": return 170;
            case "gem_360": return 360;
            case "gem_950": return 950;
            case "gem_2000": return 2000;
            default: return 0;
        }
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        Debug.LogError($"❌ Покупка {product.definition.id} не удалась: {failureReason}");
        HandlePurchaseFailure(product.definition.id, failureReason.ToString());
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
        Debug.LogError($"❌ Покупка {product.definition.id} не удалась: {failureDescription.reason}");
        HandlePurchaseFailure(product.definition.id, failureDescription.reason.ToString());
    }

    private void HandlePurchaseFailure(string productId, string reason)
    {
        // Сбрасываем флаг покупки
        isPurchasing = false;
        
        string message = "Purchase failed";
        if (reason.Contains("Cancelled") || reason.Contains("UserCancelled"))
        {
            message = "Purchase cancelled";
        }
        
        ShowMessage(message, 2f);
        
        // Уведомляем PanelShop
        if (PanelShop.Instance != null)
        {
            PanelShop.Instance.OnPurchaseFailed(productId, reason);
        }
    }

    // ============== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==============

    private void ShowMessage(string message, float duration)
    {
        if (PlayManager.Instance != null && PlayManager.Instance.commonUI != null)
        {
            PlayManager.Instance.commonUI.SetToast(message, duration);
        }
        else
        {
            Debug.Log($"Сообщение: {message}");
        }
    }

    // Получить цену товара для отображения в UI
    public string GetProductPrice(string productId)
    {
        if (!IsInitialized()) return "Loading...";
        
        Product product = _storeController.products.WithID(productId);
        if (product != null && product.metadata != null)
        {
            return product.metadata.localizedPriceString;
        }
        
        return "N/A";
    }

    // Получить название товара
    public string GetProductTitle(string productId)
    {
        if (!IsInitialized()) return "";
        
        Product product = _storeController.products.WithID(productId);
        if (product != null && product.metadata != null)
        {
            return product.metadata.localizedTitle;
        }
        
        return "";
    }

    // Проверить, инициализирован ли IAP
    public bool IsIAPInitialized()
    {
        return IsInitialized();
    }
}