#include "User.h"
#include <iostream>

User::User(string uname, string pwd) 
    : username(uname), password(pwd), profileInfo(""), friendsHead(nullptr) {}

User::~User() {
    FriendNode* current = friendsHead;
    while (current != nullptr) {
        FriendNode* temp = current;
        current = current->next;
        delete temp;
    }
}

string User::getUsername() {
    return username;
}

string User::getProfileInfo() {
    return profileInfo;
}

void User::setProfileInfo(string info) {
    profileInfo = info;
}

bool User::checkPassword(string pwd) {
    return password == pwd;
}

void User::addFriend(string friendUsername) {
    if (isFriend(friendUsername)) {
        cout << friendUsername << " is already your friend!" << endl;
        return;
    }
    
    FriendNode* newFriend = new FriendNode(friendUsername);
    newFriend->next = friendsHead;
    friendsHead = newFriend;
    cout << friendUsername << " added to friends list!" << endl;
}

void User::removeFriend(string friendUsername) {
    if (friendsHead == nullptr) {
        cout << "Friends list is empty!" << endl;
        return;
    }
    
    if (friendsHead->username == friendUsername) {
        FriendNode* temp = friendsHead;
        friendsHead = friendsHead->next;
        delete temp;
        cout << friendUsername << " removed from friends list!" << endl;
        return;
    }
    
    FriendNode* current = friendsHead;
    while (current->next != nullptr) {
        if (current->next->username == friendUsername) {
            FriendNode* temp = current->next;
            current->next = current->next->next;
            delete temp;
            cout << friendUsername << " removed from friends list!" << endl;
            return;
        }
        current = current->next;
    }
    
    cout << friendUsername << " not found in friends list!" << endl;
}

void User::displayFriends() {
    if (friendsHead == nullptr) {
        cout << "No friends in your list!" << endl;
        return;
    }
    
    cout << "Your Friends:" << endl;
    FriendNode* current = friendsHead;
    int count = 1;
    while (current != nullptr) {
        cout << count << ". " << current->username << endl;
        current = current->next;
        count++;
    }
}

bool User::isFriend(string username) {
    FriendNode* current = friendsHead;
    while (current != nullptr) {
        if (current->username == username) {
            return true;
        }
        current = current->next;
    }
    return false;
}

FriendNode* User::getFriendsHead() {
    return friendsHead;
}