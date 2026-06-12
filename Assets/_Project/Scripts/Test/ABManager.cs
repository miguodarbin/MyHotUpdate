using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// 主要是调用里面的LoadABRes这个公开接口，来加载AB包里的资源
/// </summary>
public class ABManager : XSingletonAutoMono<ABManager>
{
    //避免重复加载AB包 - 字典
    private Dictionary<string, AssetBundle> _assetBundleDict = new Dictionary<string, AssetBundle>();

    private string _assetBundlePath = Application.streamingAssetsPath;

    public string AssetBundlePath
    {
        get { return _assetBundlePath; }
        set { _assetBundlePath = value; }
    }

    public string MainAssetBundleName
    {
        get
        {
#if UNITY_IOS
            return "IOS";
#elif UNITY_ANDROID
            return "Android";
#else
            return "PC";
#endif
        }
    }

    private AssetBundle _mainBundle;
    private AssetBundleManifest _manifest;


    private void LoadMainOrDependBundle(string packageName)
    {
        //如果主包是空的，就加载主包和主包里的依赖文件,并把主包记录到字典
        if (this._mainBundle == null)
        {
            var mainBundle = AssetBundle.LoadFromFile(AssetBundlePath + "/" + MainAssetBundleName);
            if (mainBundle == null)
            {
                Debug.LogError(AssetBundlePath + "/" + MainAssetBundleName + ":加载主包失败");
                return;
            }

            if (_assetBundleDict.ContainsKey(MainAssetBundleName))
            {
                Debug.LogError("已经加载过主包了？？");
                return;
            }

            this._mainBundle = mainBundle;
            _assetBundleDict.Add(MainAssetBundleName, mainBundle);

            //加载依赖文件
            if (_manifest != null)
            {
                Debug.LogWarning("将用新的主包依赖文件覆盖旧的依赖文件");
            }

            _manifest = _mainBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
            if (_manifest == null)
            {
                Debug.LogError(_manifest + ":依赖文件加载失败");
                return;
            }
        }


        //如果字典里没有这个资源包，就加载资源包的依赖包和资源包,并记录到字典
        if (!_assetBundleDict.ContainsKey(packageName))
        {
            var dependInfos = _manifest.GetAllDependencies(packageName);

            foreach (var dependInfo in dependInfos)
            {
                var dependPackage = AssetBundle.LoadFromFile(AssetBundlePath + "/" + dependInfo);
                if (dependPackage == null || _assetBundleDict.ContainsKey(dependInfo))
                {
                    Debug.LogError(dependInfo + "依赖包加载失败,可能为空或者重复加载");
                    return;
                }


                _assetBundleDict.Add(dependInfo, dependPackage);
            }

            //加载资源包 
            var package = AssetBundle.LoadFromFile(AssetBundlePath + "/" + packageName);
            if (package == null)
            {
                Debug.LogError("加载资源包失败");
                return;
            }

            _assetBundleDict.Add(packageName, package);
        }
    }

    //加载资源-普通
    public Object GetAssetBundleRes(string packageName, string resName)
    {
        //加载一下主包或者依赖包
        LoadMainOrDependBundle(packageName);
        var obj = _assetBundleDict[packageName].LoadAsset(resName);
        return obj;
    }

    //异步加载资源-普通
    public void GetAssetBundleResAsync(string packageName, string resName, Action callback)
    {
        LoadMainOrDependBundle(packageName);
    }

    private IEnumerator LoadAssetAsync(string packageName, string resName, Action<Object> callback)
    {
        var request = _assetBundleDict[packageName].LoadAssetAsync(resName);
        yield return request;
        if (request.asset != null)
        {
            callback.Invoke(request.asset);
        }
        else
        {
            Debug.LogError("加载失败，找不到资源或者资源类型不匹配");
        }
    }


    //加载资源-泛型
    public T GetAssetBundleRes<T>(string packageName, string resName) where T : Object
    {
        LoadMainOrDependBundle(packageName);
        T obj = _assetBundleDict[packageName].LoadAsset<T>(resName);
        return obj;
    }

    //异步加载资源-泛型
    public void GetAssetBundleResAsync<T>(string packageName, string resName, Action<T> callback) where T : Object
    {
        LoadMainOrDependBundle(packageName);
        StartCoroutine(LoadAssetAsync(packageName, resName, callback));
    }

    private IEnumerator LoadAssetAsync<T>(string packageName, string resName, Action<T> callback) where T : Object
    {
        var request = _assetBundleDict[packageName].LoadAssetAsync<T>(resName);
        yield return request;
        if (request.asset != null && request.asset is T asset)
        {
            callback.Invoke(asset);
        }
        else
        {
            Debug.LogError("加载失败，找不到资源或者资源类型不匹配");
        }
    }

    //加载资源-type
    public Object GetAssetBundleRes(string packageName, string resName, Type type)
    {
        LoadMainOrDependBundle(packageName);
        var obj = _assetBundleDict[packageName].LoadAsset(resName, type);
        return obj;
    }

    //异步加载资源-type
    public void GetAssetBundleResAsync<T>(string packageName, string resName, Type type, Action<Object> callback)
    {
        LoadMainOrDependBundle(packageName);
    }

    private IEnumerator LoadAssetAsync(string packageName, string resName, Type type, Action<Object> callback)
    {
        var request = _assetBundleDict[packageName].LoadAssetAsync(resName, type);
        yield return request;
        if (request.asset != null)
        {
            callback.Invoke(request.asset);
        }
        else
        {
            Debug.LogError("加载失败，找不到资源或者资源类型不匹配");
        }
    }


    public void UnloadAssetBundle(string packageName)
    {
        if (!_assetBundleDict.ContainsKey(packageName))
        {
            Debug.LogError("没有这包可以卸载");
            return;
        }

        _assetBundleDict[packageName].Unload(false);
        _assetBundleDict.Remove(packageName);
    }

    public void UnloadAllAssetBundle()
    {
        AssetBundle.UnloadAllAssetBundles(false);
        _assetBundleDict.Clear();
    }
}