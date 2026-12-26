using UnityEngine;

public class TankPlacement : MonoBehaviour
{
    public GameObject tank;
    bool isPlased = false;

    void OnMouseDown()
    {
        if(!isPlased)
        {
            GameObject newTank = Instantiate(tank, transform.position, Quaternion.identity);
            isPlased = true;
            gameObject.SetActive(false);
        }
    }

}
