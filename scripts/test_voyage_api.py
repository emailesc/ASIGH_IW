"""
ASIGH.Assistant - Test Voyage API
Archivo: test_voyage_api.py
Propósito: Script de prueba para la API de Voyage AI
"""

import requests
import json

VOYAGE_API_ENDPOINT = "https://api.voyageai.com/v1/embeddings"
VOYAGE_MODEL = "voyage-3"

def test_voyage_embedding(api_key, text):
    """
    Prueba generación de embedding con Voyage AI
    
    Args:
        api_key: API key de Voyage AI
        text: Texto a convertir en embedding
        
    Returns:
        dict: Resultado con embedding o error
    """
    headers = {
        "Authorization": f"Bearer {api_key}",
        "Content-Type": "application/json"
    }
    
    payload = {
        "model": VOYAGE_MODEL,
        "input": text
    }
    
    try:
        response = requests.post(VOYAGE_API_ENDPOINT, headers=headers, json=payload)
        response.raise_for_status()
        
        result = response.json()
        embedding = result['data'][0]['embedding']
        
        return {
            'success': True,
            'dimensions': len(embedding),
            'embedding_sample': embedding[:5]  # Primeros 5 valores
        }
        
    except Exception as e:
        return {
            'success': False,
            'error': str(e)
        }

if __name__ == '__main__':
    print("Voyage API Test Script")
    print("Configure API_KEY en el script antes de ejecutar")
    
    # TODO: Configurar API_KEY
    API_KEY = "VOYAGE_API_KEY_HERE"
    TEST_TEXT = "Este es un texto de prueba para generar embeddings."
    
    if API_KEY == "VOYAGE_API_KEY_HERE":
        print("ERROR: Configure API_KEY antes de ejecutar")
    else:
        result = test_voyage_embedding(API_KEY, TEST_TEXT)
        print(json.dumps(result, indent=2))
