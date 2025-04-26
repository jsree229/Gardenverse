using UnityEngine;

public class WaterPourer : MonoBehaviour
{
    public Transform spoutDirection;
    public ParticleSystem waterParticles;
    public float pourAngleThreshold = 90f;

    void Update()
    {
        // Check the angle between the spout forward direction and world down
        float angle = Vector3.Angle(spoutDirection.forward, Vector3.down);

        if (angle < pourAngleThreshold)
        {
            if (!waterParticles.isPlaying)
                waterParticles.Play();
        }
        else
        {
            if (waterParticles.isPlaying)
                waterParticles.Stop();
        }
    }
}

