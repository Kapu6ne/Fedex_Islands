using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SoundSystem : MonoBehaviour
{
    public static SoundSystem Instance { get; private set; }

    public List<AudioClip> listAudioMainMusic = new List<AudioClip>();
    public List<AudioClip> listAudioThrowable = new List<AudioClip>();
    public List<AudioClip> listAudioFoxDamage = new List<AudioClip>();
    public List<AudioClip> listAudioTurtleDamage = new List<AudioClip>();


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;            
        }
    }

    public AudioClip GetClip(Playlists soundType)
    {
        List<AudioClip> ListToUse = new List<AudioClip>();
        switch (soundType)
        {
            case Playlists.Throw:
                ListToUse = listAudioThrowable;
                break;
            case Playlists.TurtleDamage:
                ListToUse = listAudioTurtleDamage;
                break;
            case Playlists.FoxDamage:
                ListToUse = listAudioFoxDamage;
                break;


        }
        return ListToUse[Random.Range(0, ListToUse.Count)];
    }

    public AudioClip GetMusic(int index)
    {
        if(index > listAudioMainMusic.Count)
        {
            index = index % listAudioMainMusic.Count;
        }
        return listAudioMainMusic[index];
    }

    [System.Serializable]
    public enum Playlists
    {
        Throw,
        TurtleDamage,
        FoxDamage
    }


}

