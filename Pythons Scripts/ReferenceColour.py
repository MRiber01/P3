import cv2
import numpy as np
from BodyParts import BodyPart

#HSV values for each bodypart

#AnkleGreen
green__lower = np.array([60,220,240])
green_upper = np.array([70,255,255])

#KneeYellow
yellow_lower = np.array([15,220,180])
yellow_upper = np.array([25,255,255])

#HipRed
red_lower = np.array([0,150,150])
red_upper = np.array([10,255,255])

#ShoulderBlue
blue_lower = np.array([85,60,200])
blue_upper = np.array([95,255,255])

def find_ref_body_part(frame, body_part):

    hsv = cv2.cvtColor(frame, cv2.COLOR_BGR2HSV)

    #selecting HSV based on bodypart
    match body_part:
        case BodyPart.Ankle.name:
            mask = cv2.inRange(hsv, green__lower, green_upper)

        case BodyPart.Knee.name:
            mask = cv2.inRange(hsv, yellow_lower, yellow_upper)

        case BodyPart.Hip.name:
            mask = cv2.inRange(hsv, red_lower, red_upper)

        case BodyPart.Shoulder.name:
            mask = cv2.inRange(hsv, blue_lower, blue_upper)

        case _:
            return None

    contours, _ = cv2.findContours(
        mask, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE
    )

    #find biggest contour
    if contours:
        biggest = max(contours, key=cv2.contourArea)

        if cv2.contourArea(biggest) > 100:
            return cv2.boundingRect(biggest)

    return None