import cv2
import os

from ReferenceColour import find_ref_body_part
from Find_Angles import find_angles
from BodyParts import BodyPart

video = cv2.VideoCapture("Assets/Material/ReferenceVideo.mp4")

body_parts = [
        BodyPart.Ankle,
        BodyPart.Knee,
        BodyPart.Hip,
        BodyPart.Shoulder
    ]

frames = video.get(cv2.CAP_PROP_FRAME_COUNT)

#folder for storing frames 
def frame_folder():
    save_path = os.path.join(
        "Assets",
        "Material",
        "FrameReferenceVideo"
    )

    if not os.path.exists(save_path):
        os.makedirs(save_path)

    return save_path

#def find_key_frames():
#    save_path = frame_folder()
#    images=[]

#    for frame_number in key_frames:
#        filename=os.path.join(save_path,f"frame(frame_number).jpg)
#        image=cv2.imread(filename)

#        if image is not None:
#        images.append(filename)
#        return images

def analyse_refvid(video):

    fps = video.get(cv2.CAP_PROP_FPS)
    save_path = frame_folder()
    frame_number = 0
    reference_data = []

  
    #goes through all frames 
    while True:
        ret, frame = video.read()

        if not ret:
            break

        points = [None, None, None, None]

        #find body parts in the used frame 
        for body_part in body_parts:

            bounding_box = find_ref_body_part(frame, body_part.name)

            if bounding_box is not None:

                x, y, w, h = bounding_box

                center_x = x+w//2
                center_y = y+h//2

                #save koordinater in the right position
                points[body_part.value] = (center_x, center_y)

                cv2.rectangle(frame,(x,y),(x+w, y+h), (0,255,0),2)
                cv2.circle(frame,(center_x, center_y),8,(255,0,255),-1)
                cv2.putText(frame,body_part.name,(center_x + 10, center_y), cv2.FONT_HERSHEY_SIMPLEX, 0.6, (255,0,255),2)

        #find angles when bodyparts are found 
        if all(point is not None for point in points):

            #ankle = points[BodyPart.Ankle.value]
            #knee = points[BodyPart.Knee.value]
            #hip = points[BodyPart.Hip.value]
            #shoulder = points[BodyPart.Shoulder.value]

            print(points)

            knee_angle, hip_angle = find_angles(points)

            print("Knee angle:", knee_angle)
            print("Hip angle:", hip_angle)

            time_sec=frame_number/fps

            cv2.putText(frame,f"Knee:{knee_angle:.1f}",(20,40),cv2.FONT_HERSHEY_SIMPLEX,1,(0,0,255),3)
            cv2.putText(frame,f"Hip:{hip_angle:.1f}", (20,80), cv2.FONT_HERSHEY_SIMPLEX,1,(255,0,0),3)
            cv2.putText(frame,f"Time:{time_sec:.2f}s", (20,120), cv2.FONT_HERSHEY_SIMPLEX,1,(0,180,0),3)

            reference_data.append([frame_number, round(time_sec, 2), round(knee_angle,1), round(hip_angle,1)])

            filename = os.path.join(save_path,f"frame{frame_number}.jpg")

            cv2.imwrite(filename, frame)

            cv2.imshow("Reference Video Analysis", frame)

            if cv2.waitKey(1) & 0xFF==ord("q"):
                break


        frame_number += 1
    return reference_data

reference_data = analyse_refvid(video)

video.release()
cv2.destroyAllWindows()