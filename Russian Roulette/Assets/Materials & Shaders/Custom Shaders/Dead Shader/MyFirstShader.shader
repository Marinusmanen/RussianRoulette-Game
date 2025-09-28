Shader "Custom/MyFirstShader"
{
	Properties
	{
		_BaseColor ("Base Color", Color) = (1,1,1,1) 
		_AlbedoMap ("Color Map", 2D) = "White" {}
		_NormalMap ("Normal Map", 2D) = "Bump" {}
		_Metallic ("Metallic Strenght", range(0,1)) = 0.0
		_MetallicMap ("Metallic Map", 2D) = "White" {}
		_Smoothness ("Smoothness Strenght", range(0,1)) = 0.0
		_SmoothnessMap ("Smoothness/Roughness Map", 2D) = "White" {}
		_AOMap ("Ambient Occlusion Map", 2D) = "White" {}
	}

	SubShader
	{
		Tags { "RenderPipeline"="HDRenderPipeline" }

		Pass
		{
			Name "PBRPass"

			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 4.5

			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
			#include "Packages/com.unity.render-pipelines.high-definition/Runtime/Material/Lit/Lit.hlsl"

			// Textures
			TEXTURE2D(_AlbedoMap);
			SAMPLER(sampler_AlbedoMap);

			TEXTURE2D(_NormalMap);
			SAMPLER(sampler_NormalMap);

			TEXTURE2D(_MetallicMap);
			SAMPLER(sampler_MetallicMap);

			TEXTURE2D(_SmoothnessMap);
			SAMPLER(sampler_SmoothnessMap);

			TEXTURE2D(_AOMap);
			SAMPLER(sampler_AOMap);

			ZERO_INITIALIZE(SurfaceData, surfaceData);
			surfaceData.baseColor = albedo;
			surfaceData.normalWS = normalWS;
			surfaceData.metallic = metallicSample;
			surfaceData.smoothness = smoothnessSample;
			surfaceData.ambientOcclusion = aoSample;

			float4 _BaseColor;
			float _Metallic;
			float _Smoothness;
			float4 _AlbedoMap_ST;
			

			struct Attributes
			{
				float3 positionOS : POSITION;
				float3 normalOS : NORMAL;
				float4 tangentOS : TANGENT;
				float2 texcoord0 : TEXCOORD0;
			};

			struct Varyings
			{
				float4 positionCS	: SV_POSITION;
				float2 uv			: TEXCOORD0;
				float3 normalWS		: TEXCOORD1;
				float3 tangentWS	: TEXCOORD2;
				float3 bitangentWS  : TEXCOORD3;
				float3 worldPos     : TEXCOORD4;
			};

			Varyings vert(Attributes IN)
			{
				Varyings OUT;

				OUT.positionCS = TransformObjectToHClip(IN.positionOS);

				float4 worldpos4 = mul(unity_ObjectToWorld, float4(IN.positionOS, 1.0));
				OUT.worldPos = worldpos4.xyz;

				OUT.normalWS = normalize(mul((float3x3)unity_ObjectToWorld, IN.normalOS));
				OUT.tangentWS = normalize(mul((float3x3)unity_ObjectToWorld, IN.tangentOS.xyz));
				OUT.bitangentWS = cross(OUT.normalWS, OUT.tangentWS) * IN.tangent.w;

				OUT.uv = TRANSFORM_TEX(IN.texcoord0, _AlbedoMap);

				return OUT;
				}

			float4 frag(Varyings IN) : SV_Target
			{
				ZERO_INITIALIZE(SurfaceData, surfaceData);

				// SAMPLE MAPS
				float3 albedo = SAMPLE_TEXTURE2D(_AlbedoMap, sampler_AlbedoMap, IN.uv).rgb * _BaseColor.rgb;
				float3 normalSample = SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, IN.uv).xyz;
				float metallicSample = SAMPLE_TEXTURE2D(_MetallicMap, sampler_MetallicMap, IN.uv).r * _Metallic;
				float smoothnessSample = SAMPLE_TEXTURE2D(_SmoothnessMap, sampler_SmoothnessMap, IN.uv).r * _Smoothness;
				float aoSample = SAMPLE_TEXTURE2D(_AOMap, sampler_AOMap, IN.uv).r;

				// PREPARE NORMAL
				float3 normalTS = UnpackNormal(normalSample);
				// Transform normal from tangent space to world space
				float3x3 TBN = float3x3(IN.tangentWS, IN.bitangentWS, IN.normalWS);
				float3 normalWS = normalize(mul(TBN, normalTS));

				//VIEW DIRECTION
				float3 viewDirWS = normalize(_WorldSpaceCameraPos - IN.worldPos);

				// ASSIGN SURFACE DATA
				surfaceData.baseColor = albedo;
				surfaceData.normalWS = normalWS;
				surfaceData.metallic = metallicSample;
				surfaceData.perceptualSmoothness = smoothnessSample;
				surfaceData.ambientOcclusion = aoSample;

				//BSDF SETUP
				BSDFData bsdfData;
				ZERO_INITIALIZE(BSDFData, bsdfData);
				FillMaterialStandard(surfaceData, bsdfData);

				//EVALUATE LIGHTING
				float3 color = EvaluateBSDF_PBR(bsdfData, IN.worldPos, viewDirWS);

				return float4(color, 1.0);
			}

			ENDHLSL
		}
	}

	Fallback Off
}