
using UnityEngine;

public class CollisionParticle : MonoBehaviour
{
    public ParticleSystem particle;

    private void OnCollisionEnter(Collision collision)
    {
        // Çarpışma noktasını al
        ContactPoint contact = collision.contacts[0];

        // Önceki partikülleri temizle
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Clear();

        // Partikülü çarpışma noktasına taşı
        particle.transform.position = contact.point;

        // Partikülün yönünü yüzey normaline göre ayarla
        particle.transform.rotation =
            Quaternion.FromToRotation(Vector3.up, contact.normal);

        // Partikülü oynat
        particle.Play();
    }
}