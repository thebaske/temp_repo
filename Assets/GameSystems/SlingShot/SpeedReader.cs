using System;
using System.Collections;
using System.Collections.Generic;
using BasicTools;
using GameSystems.SlingShot;
using UnityEngine;

public class SpeedReader : MonoBehaviour
{
    [SerializeField] private SlingShotManager managger;
    [SerializeField] private float speed;
    [SerializeField] private ParticleSystem speedParticles;
    private void LateUpdate()
    {
        //speed = managger.Speed;
        int numberOfParticles = 0;
        if (speed >= 150)
        { 
            numberOfParticles = (int)BTools.RemapValues(150f, 300f, 0f, 200f, speed);
        }
        ParticleSystem.EmissionModule em = speedParticles.emission;
        em.rateOverTime = new ParticleSystem.MinMaxCurve(numberOfParticles);
    }
}
