import cv2

from ReferenceColour import find_ref_body_part
from Find_Angles import find_angles
from BodyParts import BodyPart

#folder for storing frames 
#def frame_folder():
#    save_path = os.path.join(
#        "Assets",
#        "Material",
#        "FrameReferenceVideo"
#    )

#    if not os.path.exists(save_path):
#        os.makedirs(save_path)

#    return save_path

def analyse_refvid():

    video = cv2.VideoCapture("Assets/Material/ReferenceVideo.mp4")

    #fps = video.get(cv2.CAP_PROP_FPS)
    #save_path = frame_folder()
    frame_number = 0
    reference_data = {}

    body_parts = [
        BodyPart.Ankle,
        BodyPart.Knee,
        BodyPart.Hip,
        BodyPart.Shoulder
    ]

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

        #find angles when bodyparts are found 
        if all(point is not None for point in points):

            knee_angle, hip_angle = find_angles(points)

            reference_data[frame_number] ={
                "coordinates": points,
                "knee_angle": knee_angle,
                "hip_angle": hip_angle
            }

        frame_number += 1
    video.release()
    return reference_data

