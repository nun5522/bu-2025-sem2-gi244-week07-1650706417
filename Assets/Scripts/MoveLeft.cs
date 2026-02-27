using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;
    private PlayerController player;
    //สร้างตัวแปร player เพื่อให้ใช้ได้ใน Start และ Update

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerGo = GameObject.Find("Player");
        player = playerGo.GetComponent<PlayerController>();
        //ค้นหา Player ครั้งเดียวใน Start แทนที่จะหาใน Update ทุกๆครั้ง
    }

    // Update is called once per frame
    void Update()
    {
        
        if (player.isGameOver == true)
        {
            return;
        }

        transform.Translate(speed * Vector3.left * Time.deltaTime);
    }
}
