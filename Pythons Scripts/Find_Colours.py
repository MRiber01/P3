import cv2
import numpy as np

from BodyParts import BodyPart

#Variables to adjust:
#The minimum size for detection of color
area_size = 400

#Kernel size for scanning over images:
kernel = np.ones((5, 5), np.uint8)

#Initial thresholds for finding colors:
#Pink color (Ankle):
pink_lower = np.array([160, 35, 100], np.uint8)
pink_upper = np.array([170, 150, 255], np.uint8)
#Red color (Hip)
red_lower = np.array([2, 200, 100], np.uint8)
red_upper = np.array([14, 255, 255], np.uint8)
#Yellow color (Knee)
yellow_lower = np.array([20, 100, 100], np.uint8)
yellow_upper = np.array([30, 255, 255], np.uint8)
#Blue color (Shoulder)
blue_lower = np.array([90, 130, 25], np.uint8)
blue_upper = np.array([97, 255, 255], np.uint8)


def find_body_part(img, point, body_part):
    color_lower = None
    color_upper = None

    match body_part:
        case BodyPart.Ankle.name:
            color_lower = pink_lower
            color_upper = pink_upper
        case BodyPart.Knee.name:
            color_lower = yellow_lower
            color_upper = yellow_upper
        case BodyPart.Hip.name:
            color_lower = red_lower
            color_upper = red_upper
        case BodyPart.Shoulder.name:
            color_lower = blue_lower
            color_upper = blue_upper

    color_mask = cv2.inRange(img, color_lower, color_upper)
    color_mask = cv2.dilate(color_mask, kernel)

    contours, hierarchy = cv2.findContours(color_mask, cv2.RETR_TREE, cv2.CHAIN_APPROX_SIMPLE)
    for pic, contour in enumerate(contours):
        area = cv2.contourArea(contour)
        if area > area_size:
            x,y,w,h = cv2.boundingRect(contour)

            img = cv2.rectangle(img, (x, y),
                                (x + w, y + h),
                                (0, 0, 0), 2)

            cv2.putText(img, body_part, (x, y),
                        cv2.FONT_HERSHEY_SIMPLEX, 1.0,
                        (0, 0, 255))
            point = (x + (w / 2), y + (h / 2))

    return img, point

def adapt_color_threshold(img, point, body_part):
    print("")


def find_all_body_parts(img):
    img = cv2.cvtColor(img, cv2.COLOR_BGR2HSV)
    body_parts = [BodyPart.Ankle.name, BodyPart.Knee.name, BodyPart.Hip.name, BodyPart.Shoulder.name]
    points = [0,0,0,0]

    for i in range(4):
        img, points[i] = find_body_part(img, points[i], body_parts[i])
        #adapt_color_threshold(img, points[i], body_parts[i])

    img = cv2.cvtColor(img, cv2.COLOR_HSV2BGR)
    return img, points