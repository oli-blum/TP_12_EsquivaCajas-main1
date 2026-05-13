using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaCollisionDetection : MonoBehaviour
{
    private Vector3 posicionInicial;
    private Rigidbody rb;

    private float[] posicionesX = { -2f, 0f, 2f };

    public float gravedad = 1f;

    void Start()
    {
        posicionInicial = transform.position;
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            Destroy(col.gameObject);
        }

        if (col.gameObject.CompareTag("Piso"))
        {
            rb.velocity = Vector3.zero;

            float randomX = posicionesX[Random.Range(0, posicionesX.Length)];

            transform.position = new Vector3(
                randomX,
                posicionInicial.y,
                posicionInicial.z
            );

            gravedad += 0.25f;

            rb.AddForce(Vector3.down * gravedad, ForceMode.Impulse);
        }
    }
}
