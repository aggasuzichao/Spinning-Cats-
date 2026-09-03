# AR Image Tracking

A Unity and Vuforia augmented reality application that detects two image targets at once and overlays an animated 3D model on each. University project, 2025.

## What is in this repository

Most of this project was built in the Unity editor rather than in code: configuring the Vuforia image target database, tuning the targets themselves, and setting up the scene. The one script written for it is the animation driver, and it is short. It is here so the repository is not empty, not because it is the interesting part.

## The part that took the work

Vuforia rates an image target from zero to five stars based on how many trackable features it can extract from the image. The first targets rated poorly and tracking flickered, particularly with two targets in frame at once.

Fixing that meant analysing candidate images for local contrast and edge density, then choosing images with irregular high-contrast detail rather than large flat regions or repeating patterns. Repeating patterns are the worst case: the tracker cannot tell one region from another, so it cannot decide where it is looking. The rebuilt targets reached a five star rating, and simultaneous tracking of two targets became stable.

## Deployment

Originally targeted at Android, then moved to Windows with a webcam because of iOS build constraints. Vuforia supports both, but camera permissions and aspect handling differ between them, so it is not a no-op switch.

## The script

Assets/Scripts/ScriptSpinBehavior.cs rotates the overlaid model. It multiplies the rotation by Time.deltaTime so the speed is frame-rate independent. That matters more in AR than in a normal scene, because frame rate moves with tracking load, and a fixed per-frame rotation visibly speeds up and slows down as the target moves.

Agga Thu, Bangkok. agga.suzichao@gmail.com
