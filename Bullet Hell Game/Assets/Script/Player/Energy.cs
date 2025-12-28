using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Energy : MonoBehaviour
{
    public float currentEnergy;
    public float maxEnergy;
    public float energyRegenRate = 0.1f;
    public Image energyBar;
    
    // Start is called before the first frame update
    void Start()
    {
        maxEnergy = currentEnergy;
        UpdateEnergyBarUI();
    }

    // Update is called once per frame
    void Update()
    {
       // Regenerate energy over time
        currentEnergy += energyRegenRate * Time.deltaTime;

        energyBar.fillAmount = Mathf.Clamp(currentEnergy / maxEnergy, 0, 1);
        UpdateEnergyBarUI();
    }

    private void UpdateEnergyBarUI()
    {
        energyBar.fillAmount = currentEnergy / maxEnergy;
    }
}
