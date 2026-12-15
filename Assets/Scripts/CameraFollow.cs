using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Transform limiteInferior;
    public float suavidade;
    public Vector3 offset = new Vector3(0, 0, -10);

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        Vector3 alvo = player.position + offset;

        // Limite inferior: a borda de baixo da tela nunca passa do fim do chão
        if (limiteInferior != null)
        {
            float yMinimo = limiteInferior.position.y + cam.orthographicSize;

            if (alvo.y < yMinimo)
            {
                alvo.y = yMinimo;
            }
        }

        if (suavidade <= 0)
        {
            transform.position = alvo;
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, alvo, suavidade * Time.deltaTime);
        }
    }
}
