#ifndef WINDDISPLACEMENT_INCLUDED
#define WINDDISPLACEMENT_INCLUDED

static const float _StrongWindThreshold = 10;


//Noise map 
#include "Cgics/mpsrdnoise2.hlsl"

float _NoiseScale;
float _NoiseSpeed;
float _NoiseStrength;

//General Wind
vector _WindDirection;
float _WindSpeed;
float _WindStrength;
            
//Vertext Wind
float _ObjectHeight;
float _WindHeightThreshold;

//Breathing felling
float _BreathSpeed;
float _BreathAmount;
vector _BreathDirection;

#pragma multi_compile_instancing

//Simple noise
float hash11(float p)
{
    p = frac(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return frac(p);
}

float3 ApplyWindDisplacement(float3 localPos)
{
    //計算物件高度與pivo 高度的關係
    float factor = saturate(abs(localPos.y) / abs(_ObjectHeight));
    float power = pow(factor, _WindHeightThreshold);
    float3 worldPos = mul(unity_ObjectToWorld, float4(0,0,0,1)).xyz;
    float treeSeed = hash11(worldPos.x*13.7 + worldPos.z*29.3) * 6.28318;
    //float phase = localPos.x * 3.7 + localPos.z * 5.3;
    
    float2 grad;
    float noise = mpsrdnoise2(float2(localPos.x, localPos.z)*_NoiseScale+_Time.y * abs(_NoiseSpeed),
        float2(0,0),0,false,float4(0,0,0,0),grad);
                
    #if defined(_HEIGHTSWAY_ON)
    //Calculate the wave use sin() and Multiply Time to mesure movement ~~~~~~
    float s = sin(_Time.y * _WindSpeed + treeSeed);
    float waveMotion = s*0.5+0.5; // an ordinary wave ( from 1~ 0 / -1 ~ 0) 
    float lean = saturate(_WindStrength / _StrongWindThreshold);
    float center = lerp(0.5, 0.85,lean); // == center = 0.5 + lean * 0.35;
    float waveMotion2 = s * 0.1 + center ;
    float windWave = lerp(waveMotion,waveMotion2, lean);
    windWave+= ((noise-1.0)*0.5) * _NoiseStrength;
    
    localPos.xz += _WindDirection.xz * windWave * power *_WindStrength; // keep the sin wave in range 1 ~ 0
    #endif
    float phase = hash11(localPos.x * 12.9898 + localPos.z * 78.233) * 6.28318;
    
    #if defined(_BREATHING_ON)
    //Calculate the breathing felling
    //TODO: 有沒有辦法可以弄比較有節奏的呼吸
    localPos.xyz += _BreathDirection.xyz *sin(_Time.y * _BreathSpeed+phase) *_BreathAmount;
    #endif   
    
    return localPos;
}

#endif