using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicalBackground : MonoBehaviour
{
    private int _index = 0;
    private AudioClip _clip;
    private AudioSource _audioSource;
    int _maxRange = 0;
    private List<int> indexList = new List<int>();

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _maxRange = SoundSystem.Instance.listAudioMainMusic.Count;
        GenerateIndexList();
        StartCoroutine(PlayMusic());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator PlayMusic()
    {
        while (true)
        {    
            // On assigne à _clip le clip numéro _index de la liste d'index générée
            _clip = SoundSystem.Instance.GetMusic(indexList[_index]);
            // On met le _clip dans l'audiosource
            _audioSource.clip = _clip;
            // On joue
            _audioSource.Play();
            // Et on incrémente l'index
            _index++;

            // Mais si on arrive au bout de la liste, il faut refaire une nouvelle liste et remettre l'index au début.
            if(_index >= _maxRange)
            {
                GenerateIndexList();
                _index = 0;
            }
            yield return new WaitForSeconds(_clip.length);
        } 
    }

    private void GenerateIndexList()
    {
        // On commence par vider la liste en cours
        indexList.Clear();

        // Pour faire une liste d'index aléatoirement, on tire au sort un chiffre dans la Range et si il est pas dans la liste on l'ajoute.
        // On boucle tant que la liste ne contient pas autant d'index que de pistes à jouer (maxRange)
        while (indexList.Count < _maxRange)
        {
            int temp = Random.Range(0, _maxRange);
            if (!indexList.Contains(temp))
            {
                indexList.Add(temp);
            }
        }
    }
}

/* Note pour plus tard 
 Le fait de reset la liste et de la refaire n'est pas terrible.
Se pencher sur un système de Shuffle serait plus malin.
A étudier... 
*/
