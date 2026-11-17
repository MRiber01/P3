import cv2
import os
import numpy as np

from Find_Colours import find_body_part
from Find_Angles import find_angles
from BodyParts import BodyPart

video = cv2.VideoCapture("Assets/Material/ReferenceVideo.mp4")
#le frames in the video
frames = video.get(cv2.CAP_PROP_FRAME_COUNT)
fps = video.get(cv2.CAP_PROP_FPS)

print(f"Frames: {frames}")
print(f"FPS:{fps}")

key_frames = []

def find_key_frames():
    save_path = os.path.join(
            "Assets",
            "Material",
            "ReferenceFramesVideo"
        )
    images = []
    for frame_number in key_frames:
        filename = os.path.join(
            save_path,
            f"frame{frame_number}.jpg"
        )
        image = cv2.imread(filename)

        if image is not None:
            images.append(filename)
    return images

def frame_folder():
    save_path = os.path.join(
        "Assets",
        "Material",
        "ReferenceFramesVideo"
    )

    if not os.path.exists(save_path):
        os.makedirs(save_path)

    return save_path

def save_frames(video):
    save_path = frame_folder()

    currentframe = 0 

    while True:
        ret, frame = video.read()

        if not ret:
            break

        filename = os.path.join(
            save_path,
            f"frame{currentframe}.jpg"
        )

        cv2.imwrite(filename, frame)

        currentframe +=1

    print(f"{currentframe} frames saved")

def analyse_refvid(video):
    location_points = [None, None, None, None]
    trackers = [None, None, None, None]
    body_parts = [BodyPart.Ankle, BodyPart.Knee, BodyPart.Hip, BodyPart.Shoulder]
    while True:
        ret, frame = video.read()

        if not ret:
            break
        for body_part in body_parts:
            if trackers[body_part.value] is None:
                bounding_box = find_body_part(frame, body_part.name)

        knee_angle, hip_angle = find_angles(location_points)

        print("KneeAngle:", round(knee_angle,2))
        print("HipAngle:", round(hip_angle,2))

        cv2.imshow("Video", frame)

        if cv2.waitKey(1) & 0xFF == ord('q'):
            break

frame_folder()
save_frames(video)

video = cv2.VideoCapture("Assets/Material/ReferenceVideo.mp4")

analyse_refvid(video)
video.release()
cv2.destroyAllWindows()