import cv2
import numpy as np

from BodyParts import BodyPart

#Variables to adjust:
#The minimum size for detection of color
area_size = 10

#Kernel size for scanning over images:
kernel = np.ones((5, 5), np.uint8)

#Initial thresholds for finding colors:
#Green color (Ankle):
green_lower = np.array([40, 30 , 50], np.uint8)
green_upper = np.array([90, 255, 255], np.uint8)
#Red color (Hip)
red_lower1 = np.array([0, 120, 100], np.uint8)
red_upper1 = np.array([13, 255, 255], np.uint8)
red_lower2 = np.array([170, 120, 100], np.uint8)
red_upper2 = np.array([180, 255, 255], np.uint8)
#Yellow color (Knee)
yellow_lower = np.array([13, 100, 100], np.uint8)
yellow_upper = np.array([30, 255, 255], np.uint8)
#Blue color (Shoulder)
blue_lower = np.array([90, 0, 120], np.uint8)
blue_upper = np.array([110, 255, 255], np.uint8)

def find_body_part(img, body_part):
    img = cv2.cvtColor(img, cv2.COLOR_BGR2HSV)

    match body_part:
        case BodyPart.Ankle.name:
            color_mask = cv2.inRange(img, green_lower, green_upper)
        case BodyPart.Knee.name:
            color_mask = cv2.inRange(img, yellow_lower, yellow_upper)
        case BodyPart.Hip.name:
            red_mask1 = cv2.inRange(img, red_lower1, red_upper1)
            red_mask2 = cv2.inRange(img, red_lower2, red_upper2)
            color_mask = red_mask1+red_mask2
        case BodyPart.Shoulder.name:
            color_mask = cv2.inRange(img, blue_lower, blue_upper)

    thresh_img = threshold_picture(img, color_mask, body_part)

    object_mask = cv2.inRange(thresh_img, 255, 255)
    biggest_area = area_size
    contours, hierarchy = cv2.findContours(object_mask, cv2.RETR_TREE, cv2.CHAIN_APPROX_SIMPLE)
    for contour in contours:
        area = cv2.contourArea(contour)
        if area > biggest_area:
            biggest_area = area

    bounding_box = None
    for pic, contour in enumerate(contours):
        area = cv2.contourArea(contour)
        if area >= biggest_area:
            x,y,w,h = cv2.boundingRect(contour)
            bounding_box = (x, y, w, h)
    return bounding_box

def threshold_picture(img, mask, body_part):
    thresholded = cv2.bitwise_and(img, img, mask=mask)
    kernel_erode = np.ones((5, 5), np.uint8)
    kernel_dilate = np.ones((10, 10), np.uint8)
    eroded = cv2.erode(thresholded, kernel_erode, iterations=1)
    dilated = cv2.dilate(eroded, kernel_dilate, iterations=1)

    bgr = cv2.cvtColor(dilated, cv2.COLOR_HSV2BGR)
    gray = cv2.cvtColor(bgr, cv2.COLOR_BGR2GRAY)
    binary = cv2.threshold(gray, 0, 255, cv2.THRESH_BINARY)[1]

    #cv2.imshow('thresholded,'+ body_part, thresholded)
    #cv2.imshow('Eroded', eroded)
    #cv2.imshow('bgr', bgr)
    #cv2.imshow("Dilated", dilated)
    #cv2.imshow("Binary", binary)
    #cv2.waitKey(0)

    return binary


def find_all_body_parts(img):
    img = cv2.cvtColor(img, cv2.COLOR_BGR2HSV)
    body_parts = [BodyPart.Ankle.name, BodyPart.Knee.name, BodyPart.Hip.name, BodyPart.Shoulder.name]
    points = [0,0,0,0]

    for i in range(4):
        img, points[i] = find_body_part(img, points[i], body_parts[i])

    img = cv2.cvtColor(img, cv2.COLOR_HSV2BGR)
    return img, points
