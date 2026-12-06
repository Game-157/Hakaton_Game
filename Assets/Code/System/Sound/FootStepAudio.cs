using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootStepAudio : MonoBehaviour
{
    [Header("Звуки шагов")]
    [SerializeField] private AudioClip[] footstepSounds;

    [Header("Настройки")]
    [SerializeField] private float stepInterval = 0.4f;
    [SerializeField] private float minMoveSpeed = 0.05f;
    [SerializeField] private float volume = 0.7f;

    private AudioSource audioSource;
    private Vector2 previousPosition;
    private float stepTimer;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        previousPosition = transform.position;
    }

    private void Update()
    {
        Vector2 currentPosition = transform.position;

        float distance = Vector2.Distance(
            currentPosition,
            previousPosition
        );

        float movementSpeed = 0f;

        if (Time.deltaTime > 0f)
            movementSpeed = distance / Time.deltaTime;

        previousPosition = currentPosition;

        if (movementSpeed > minMoveSpeed)
        {
            stepTimer += Time.deltaTime;

            if (stepTimer >= stepInterval)
            {
                PlayFootstep();
                stepTimer = 0f;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    private void PlayFootstep()
    {
        if (footstepSounds == null || footstepSounds.Length == 0)
            return;

        AudioClip clip = footstepSounds[
            Random.Range(0, footstepSounds.Length)
        ];

        if (clip != null)
            audioSource.PlayOneShot(clip, volume);
    }
}
