using Cysharp.Threading.Tasks;
using UnityEngine;


public class VFXController : MonoBehaviour
{
    public GameObject buff, debuff;
    private float timeCounter;

    private void Update()
    {
        /*
        if (buff.activeInHierarchy)
        {
            timeCounter += Time.deltaTime;
            if (timeCounter >= 1.2f)
            {
                timeCounter = 0f;
                buff.SetActive(value: false);
            }
        }

        if (debuff.activeInHierarchy)
        {
            timeCounter += Time.deltaTime;
            if (timeCounter >= 1.2f)
            {
                timeCounter = 0f;
                debuff.SetActive(value: false);
            }
        }
        */


        if (buff.activeInHierarchy)
        {
            Close(true);
        }

        if (debuff.activeInHierarchy)
        {
            Close(false);
        }
    }

    private async void Close(bool isHeal)
    {
        await UniTask.WaitForSeconds(1.2f);
        if (isHeal)
        {
            buff.SetActive(value: false);
        }
        else
        {
            debuff.SetActive(value: false);
        }
    }
}
