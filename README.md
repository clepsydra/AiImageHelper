# AiImageHelper
A tool to help blind people identify objects, letters, etc. including a QR code reader.

It uses Open AI Apis to access the models to analyse an image and tell the user what is seen.

## Usage
The user can hold an object in front of the camera.
When he or she presses the Space key a picture is taken and analysed.

### Image analysis
Usual images are explained to the user in a single sentence.

### QR Code
In case a QR Code is detected special handling is used:

- The QR code contains a text that starts with `@Play:`
The assumption is that this leads to an audio file on the local harddrive. That is then played to the user
- Other QR Codes are read to the user. Idea here is that messages can be given to the user.

## Configuratiom
To use this tool an API key is needed from Open AI to use their API.