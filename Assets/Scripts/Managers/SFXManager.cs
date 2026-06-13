using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager instance; //Singleton。

    public void Awake() //。
    {
        instance = this; //。
    }

    public AudioSource[] soundEffects; //The 音效 effects。

    public void PlaySFX(int sfxToPlay) //播放音效。
    {
        soundEffects[sfxToPlay].Stop(); //Stop the 音效 效果。
        soundEffects[sfxToPlay].Play(); //播放音效。
    }
    public void PlaySFXPitched(int sfxToPlay) //播放音效。
    {
        soundEffects[sfxToPlay].pitch = Random.Range(.8f,1.2f); //设置pitch。
        PlaySFX(sfxToPlay); //播放音效。
    }
}