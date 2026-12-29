# Unity Shaders

Three custom shaders built in Unity: a full-screen hallucination effect, a cel-shader and a gradient map. They're shown in a colourful room with spinning, floating objects and coloured lights, where you can fly around and change the shader settings live.

## How to Use

Open the `FullScreenEffect` scene in `Assets/Scenes` and press Play. The colourful room is built automatically, so there is lots of colour and motion to show off the shaders. Fly around the room with the camera controls below and use the on-screen panels to change the shader settings live.

## Controls

- **Up / Down Arrow:** move forward / backward
- **Left / Right Arrow:** turn left / right
- **Q / E:** move down / up
- **B:** turn around 180 degrees
- **Hold Right Mouse Button:** look around
- **Left Shift:** move faster

## Shader Features

- **Full-screen hallucination effect:** screen waves, RGB colour split, blur, hue cycling, ghost double image and camera shake. Select the Main Camera during Play mode and change the sliders under Effect Settings in the Inspector (Intensity controls the overall strength).
- **Cel-shading:** the Cel-Shader Controls panel changes where each of the 4 shading bands starts.
  - Basic mode (checkbox off): each band is a flat colour, with a hue slider per band.
  - Bonus mode (checkbox on): keeps the object's texture and darkens/lightens it per band.
- **Gradient map:** the Gradient Map Controls panel switches between the Sunset, Toxic, Ice, Thermal and Custom palettes. Custom uses the gradient set in the Inspector. The Blend slider mixes between the original colours and the gradient-mapped colours.

## Download

Windows and Mac builds are available on the [Releases](../../releases) page.

- **Windows:** unzip, keep all the files together, and run `Optional_Shaders.exe`.
- **Mac:** unzip and open `Optional_Shaders_Assignment.app`. Since the app isn't from the App Store, the first time you may need to right-click it and choose **Open**.

## Built With

- Unity 6.0 (Built-In Render Pipeline)
- C# and HLSL shaders
