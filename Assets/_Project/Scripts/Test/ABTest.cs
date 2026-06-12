using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ABTest : MonoBehaviour
{
    public Image image;

    private void Start()
    {
        ABManager.Instance.GetAssetBundleResAsync<Sprite>("head", "23_11100001", OnSpriteLoaded);

        // var cubePrefab = ABManager.Instance.GetAssetBundleRes("model", "Cube");
        // if (cubePrefab == null)
        // {
        //     Debug.LogError("Null");
        //     return;
        // }
        //
        // Instantiate(cubePrefab);


        // AssetBundle ab = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/" + "model");
        // var cubePrefab = ab.LoadAsset("Cube", typeof(GameObject)) as GameObject;
        //
        // //加载主包
        // var manifest = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/" + "PC");
        // //加载主包中的主包文件
        // var manifestFile = manifest.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
        // var dependInfo = manifestFile.GetAllDependencies("model");
        // foreach (var dep in dependInfo)
        // {
        //     Debug.Log(dep);
        //     AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/" + dep);
        // }
        //
        // Instantiate(cubePrefab);
        //
        //
        // //StartCoroutine(LoadResASync("head", "23_11100001"));
    }

    private void OnSpriteLoaded(Sprite sprite)
    {
        image.sprite = sprite;
    }

    // private IEnumerator LoadResASync(string bundleName, string assetName)
    // {
    //     var assetBundle = AssetBundle.LoadFromFileAsync(Application.streamingAssetsPath + "/" + bundleName);
    //     yield return assetBundle;
    //     var sprite = assetBundle.assetBundle.LoadAsset<Sprite>(assetName);
    //     if (sprite == null)
    //     {
    //         Debug.LogError("Sprite not found");
    //         yield break;
    //     }
    //
    //     image.sprite = sprite;
    // }

    //private void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.Space))
    //     {
    //         AssetBundle.UnloadAllAssetBundles(false);
    //     }
    //}
}