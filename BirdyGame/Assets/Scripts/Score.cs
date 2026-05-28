using UnityEngine;

public class score : MonoBehaviour
{
    private void OnTriggerEnter2D()
    {
        GameManager.Instance.InCreaseScore();
    }
}
