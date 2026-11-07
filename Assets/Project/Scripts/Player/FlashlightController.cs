using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Light spotLight;
    [SerializeField] private float maxBatteryTime = 90f;
    [SerializeField] private float warningBatteryTime = 5f;
    [Range(0f, 1f)][SerializeField] private float flickerProbability = 0.1f;

    [SerializeField]private float currentBattery;

    void Start()
    {
        currentBattery = maxBatteryTime;
    }

    void Update()
    {
        if(currentBattery > 0)
        {
            currentBattery -= Time.deltaTime;

            // バッテリー残量が少なくなったら点滅させる
            if(currentBattery <= warningBatteryTime)
            {
                if(spotLight != null)
                {
                    spotLight.intensity = Random.Range(0.5f, 2.0f);
                    spotLight.enabled = Random.value > flickerProbability;
                }
            }

            if(currentBattery <= 0)
            {
                currentBattery = 0;
                if (spotLight != null) spotLight.enabled = false;
            }
        }
    }

    // 電池を使ったときに呼ばれる回復処理
    public void AddBattery(float amount)
    {
        currentBattery += amount;
        if(currentBattery > maxBatteryTime)
        {
            currentBattery = maxBatteryTime;
        }

        if (spotLight != null) spotLight.enabled = true;
    }
}
