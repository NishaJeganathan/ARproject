using UnityEngine;

public class StartAirParticles : MonoBehaviour
{
    // Assign only the airflow particle systems in the Inspector
    public ParticleSystem airFlow_L;
    public ParticleSystem airFlow_R;
    public ParticleSystem airFlowThroughTrachea;

    void Start()
    {
        if (airFlow_L != null) airFlow_L.Play();
        if (airFlow_R != null) airFlow_R.Play();
        if (airFlowThroughTrachea != null) airFlowThroughTrachea.Play();

        Debug.Log("✅ Airflow particles started!");
    }
}
