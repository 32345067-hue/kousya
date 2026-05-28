using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    Rigidbody rb;
    float speed = 3.0f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }


    void Update()
    {
        Vector3 movement = Vector3.zero;

        // 各方向の移動を加算
        if (Input.GetKey(KeyCode.W))
        {
            movement += transform.forward;
        }

        if (Input.GetKey(KeyCode.S))
        {
            movement -= transform.forward;
        }

        if (Input.GetKey(KeyCode.D))
        {
            movement += transform.right;
        }

        if (Input.GetKey(KeyCode.A))
        {
            movement -= transform.right;
        }

        // 速度を設定
        rb.velocity = movement * speed;
    }
}
