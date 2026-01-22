"""
ASIGH.Assistant - Extract Word Documents
Archivo: extract_word.py
Propósito: Extrae contenido de archivos Word usando python-docx
"""

from docx import Document
import json
import sys

def extract_word_document(file_path):
    """
    Extrae estructura de un documento Word
    
    Args:
        file_path: Ruta al archivo .docx
        
    Returns:
        dict: Estructura del documento con párrafos y estilos
    """
    try:
        doc = Document(file_path)
        
        structure = {
            'fileName': file_path,
            'paragraphs': [],
            'sections': []
        }
        
        for i, para in enumerate(doc.paragraphs):
            structure['paragraphs'].append({
                'index': i,
                'text': para.text,
                'style': para.style.name if para.style else 'Normal',
                'level': get_heading_level(para.style.name if para.style else 'Normal')
            })
        
        return structure
        
    except Exception as e:
        return {'error': str(e)}

def get_heading_level(style_name):
    """Obtiene nivel de heading desde el nombre del estilo"""
    if 'Heading 1' in style_name:
        return 1
    elif 'Heading 2' in style_name:
        return 2
    elif 'Heading 3' in style_name:
        return 3
    elif 'Heading 4' in style_name:
        return 4
    elif 'Heading 5' in style_name:
        return 5
    else:
        return 0

if __name__ == '__main__':
    if len(sys.argv) < 2:
        print("Usage: python extract_word.py <file_path>")
        sys.exit(1)
    
    file_path = sys.argv[1]
    result = extract_word_document(file_path)
    print(json.dumps(result, ensure_ascii=False, indent=2))
