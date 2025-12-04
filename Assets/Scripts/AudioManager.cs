using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioClip sliceClip, bombClip, gameOverClip;
    public AudioSource sourcePrefab;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySliceSound()
    {
        if (sliceClip == null)
        {
            return;
        }
        if (sourcePrefab)
        {
            var src = Instantiate(sourcePrefab, transform);
            src.clip = sliceClip;
            src.PlayOneShot(sliceClip);
            Destroy(src.gameObject, src.clip.length + 0.1f);
        }
        else
        {
            AudioSource.PlayClipAtPoint(sliceClip, Camera.main.transform.position);
        }
    }

    public void PlayBombSound()
    {
        if (bombClip == null)
        {
            return;
        }
        if (sourcePrefab)
        {
            var src = Instantiate(sourcePrefab, transform);
            src.clip = bombClip;
            src.PlayOneShot(bombClip);
            Destroy(src.gameObject, src.clip.length + 0.1f);
        }
        else
        {
            AudioSource.PlayClipAtPoint(bombClip, Camera.main.transform.position);
        }
    }

    public void PlayGameOverSound()
    {
        if (gameOverClip == null)
        {
            return;
        }
        if (sourcePrefab)
        {
            var src = Instantiate(sourcePrefab, transform);
            src.clip = gameOverClip;
            src.PlayOneShot(gameOverClip);
            Destroy(src.gameObject, src.clip.length + 0.1f);
        }
        else
        {
            AudioSource.PlayClipAtPoint(gameOverClip, Camera.main.transform.position);
        }
    }
}
