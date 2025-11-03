using UnityEngine;
using System;

[Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;

    [Range(0f, 1f)]
    public float volume = 0.7f;
    [Range(0.5f, 1.5f)]
    public float pitch = 1f;
    
    // Thêm biến này để phân biệt nhạc nền và SFX
    public bool loop = false;

    [HideInInspector]
    public AudioSource source;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    // Phân chia thành 2 danh sách riêng biệt
    public Sound musicSound; // Chỉ một bản nhạc nền
    public Sound[] sfxSounds; // Nhiều hiệu ứng âm thanh

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Tạo AudioSource cho nhạc nền
        musicSound.source = gameObject.AddComponent<AudioSource>();
        musicSound.source.clip = musicSound.clip;
        musicSound.source.volume = musicSound.volume;
        musicSound.source.pitch = musicSound.pitch;
        musicSound.source.loop = true; // Nhạc nền luôn lặp lại
        musicSound.source.playOnAwake = false;

        // Tạo AudioSource cho các hiệu ứng (SFX)
        foreach (Sound s in sfxSounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
            s.source.playOnAwake = false;
        }
    }

    void Start()
    {
        // Tự động bật nhạc nền khi game bắt đầu
        PlayMusic();
    }

    // Hàm bật nhạc nền
    public void PlayMusic()
    {
        if (musicSound.source != null)
        {
            musicSound.source.Play();
        }
    }

    // Hàm phát hiệu ứng âm thanh (SFX) theo tên
    public void PlaySFX(string name)
    {
        Sound s = Array.Find(sfxSounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.LogWarning("SFX Sound: " + name + " not found!");
            return;
        }

        // Dùng PlayOneShot để các SFX có thể chồng lên nhau
        s.source.PlayOneShot(s.source.clip);
    }

    public void PlayButtonClickSound()
{
    // Luôn phát âm thanh có tên "ButtonClick"
    PlaySFX("ButtonClick");
}
}
