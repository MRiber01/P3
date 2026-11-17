import cv2
import os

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

#def find_key_frames():
#    save_path = os.path.join(
#            "Assets",
#            "Material",
#            "ReferenceFramesVideo"
#        )
#    images = []
#    for frame_number in key_frames:
#        filename = os.path.join(
#            save_path,
#            f"frame{frame_number}.jpg"
#        )
#        image = cv2.imread(filename)

#        if image is not None:
#            images.append(filename)
#    return images

#def frame_folder():
#    save_path = os.path.join(
#        "Assets",
#        "Material",
#        "ReferenceFramesVideo"
#    )

#    if not os.path.exists(save_path):
#        os.makedirs(save_path)

#    return save_path

#def save_frames(video):
#    save_path = frame_folder()

#    currentframe = 0 

#    while True:
#        ret, frame = video.read()

#        if not ret:
#            break

#        filename = os.path.join(
#            save_path,
#            f"frame{currentframe}.jpg"
#        )

#        cv2.imwrite(filename, frame)

#        currentframe +=1

#    print(f"{currentframe} frames saved")

def analyse_refvid(video):
    while True:
        ret, frame = video.read()

        if not ret:
            break
        points = [None, None, None, None]

        body_parts = [
            BodyPart.Ankle,
            BodyPart.Knee,
            BodyPart.Hip,
            BodyPart.Shoulder
        ]

        for body_part in body_parts:
            bounding_box = find_body_part(frame, body_part.name)

            if bounding_box is not None:

                x, y, w, h = bounding_box

                center_x = x+w//2
                center_y = y+h//2

                points[body_part.value] = (center_x, center_y)

                cv2.circle(
                    frame,(center_x, center_y),
                    8,(255,0,255),-1
                )

                cv2.putText(
                    frame, body_part.name,
                    (center_x+10, center_y),
                    cv2.FONT_HERSHEY_SIMPLEX,0.5,
                    (255,0,255),2
                )

                cv2.rectangle(frame,( x,y), (x+w, y+h), (0,255,0), 2)

            if not None in points: 
                knee_angle, hip_angle = find_angles(points)
                
                print("KneeAngle:", round(knee_angle,2))
                print("HipAngle:", round(hip_angle,2))

        cv2.imshow("Video", frame)

        if cv2.waitKey(1) & 0xFF == ord('q'):
            break

#frame_folder()
#save_frames(video)

#video = cv2.VideoCapture("Assets/Material/ReferenceVideo.mp4")

analyse_refvid(video)
video.release()
cv2.destroyAllWindows()