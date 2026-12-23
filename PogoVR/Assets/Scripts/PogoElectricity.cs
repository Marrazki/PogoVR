
using UnityEngine;
using System.Collections;

public class PogoElectricity : MonoBehaviour
{
    public SaltoPogo salto;
    public Renderer pogoRenderer;
    public float intensidadNormal = 3f;
    public float intensidadElectrica = 10f;
    public float duracion = 0.5f;

    private MaterialPropertyBlock propiedades;
    private Coroutine efecto;

    private static readonly int ElectricIntensity =
        Shader.PropertyToID("_ElectricIntensity");

    void Awake()
    {
        propiedades = new MaterialPropertyBlock();
    }

    void OnEnable()
    {
        if (salto != null)
            salto.OnJump += ActivarElectricidad;
    }

    void OnDisable()
    {
        if (salto != null)
            salto.OnJump -= ActivarElectricidad;
    }

    void Start()
    {
        ActualizarIntensidad(intensidadNormal);
    }

    void ActivarElectricidad()
    {
        if (efecto != null)
            StopCoroutine(efecto);

        efecto = StartCoroutine(EfectoElectrico());
    }

    IEnumerator EfectoElectrico()
    {
        ActualizarIntensidad(intensidadElectrica);

        yield return new WaitForSeconds(duracion);

        ActualizarIntensidad(intensidadNormal);
        efecto = null;
    }


    void ActualizarIntensidad(float intensidad)
    {
        if (pogoRenderer == null)
        {
            Debug.LogError("PogoElectricity: falta asignar Pogo Renderer.");
            return;
        }

        if (propiedades == null)
            propiedades = new MaterialPropertyBlock();

        pogoRenderer.GetPropertyBlock(propiedades);
        propiedades.SetFloat(ElectricIntensity, intensidad);
        pogoRenderer.SetPropertyBlock(propiedades);
    }

    [ContextMenu("Probar electricidad")]
    void ProbarElectricidad()
    {
        ActualizarIntensidad(30f);
        Debug.Log("Prueba eléctrica ejecutada");
    }
}
