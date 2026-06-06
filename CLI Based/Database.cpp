#include "Database.h"
#include <iostream>
#include <fstream>
#include <sstream>

using namespace std;

Database::Database(string fname) : filename(fname) {}

bool Database::saveAll(User* users[], int userCount, Post* posts[], int postCount) {
    ofstream file(filename);
    if (!file.is_open()) {
        cout << "Error: Cannot create database file!" << endl;
        return false;
    }
    
    // Save users
    file << "USERS_START" << endl;
    file << userCount << endl;
    for (int i = 0; i < userCount; i++) {
        file << users[i]->getUsername() << endl;
        file << "defaultpass" << endl;  // Simplified password storage
        file << users[i]->getProfileInfo() << endl;
        
        // Save friends
        FriendNode* current = users[i]->getFriendsHead();
        string friendsList = "";
        while (current != nullptr) {
            friendsList += current->username + ",";
            current = current->next;
        }
        if (friendsList.empty()) {
            friendsList = "none";
        }
        file << friendsList << endl;
        file << "USER_END" << endl;
    }
    file << "USERS_END" << endl;
    
    // Save posts
    file << "POSTS_START" << endl;
    file << postCount << endl;
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr) {
            file << posts[i]->getPostId() << endl;
            file << posts[i]->getUsername() << endl;
            file << posts[i]->getContent() << endl;
            file << posts[i]->getLikes() << endl;
            file << posts[i]->getTimestamp() << endl;
            
            // NEW: Save comments
            Comment* currentComment = posts[i]->getCommentsHead();
            string commentsData = "";
            while (currentComment != nullptr) {
                commentsData += currentComment->username + "|" + currentComment->content + "||";
                currentComment = currentComment->next;
            }
            if (commentsData.empty()) {
                commentsData = "none";
            }
            file << commentsData << endl;
            
            file << "POST_END" << endl;
        }
    }
    file << "POSTS_END" << endl;
    
    file.close();
    cout << "Database saved successfully!" << endl;
    return true;
}

bool Database::loadAll(User* users[], int& userCount, Post* posts[], int& postCount) {
    ifstream file(filename);
    if (!file.is_open()) {
        cout << "No existing database found. Creating new one." << endl;
        return false;
    }
    
    // Reset counts
    userCount = 0;
    postCount = 0;
    
    string line;
    
    while (getline(file, line)) {
        if (line == "USERS_START") {
            getline(file, line);
            int totalUsers = stoi(line);
            
            for (int i = 0; i < totalUsers; i++) {
                string username, password, profileInfo, friendsList;
                
                getline(file, username);
                getline(file, password);
                getline(file, profileInfo);
                getline(file, friendsList);
                getline(file, line); // USER_END
                
                users[userCount] = new User(username, password);
                users[userCount]->setProfileInfo(profileInfo);
                
                // Load friends
                if (friendsList != "none") {
                    size_t pos = 0;
                    while ((pos = friendsList.find(',')) != string::npos) {
                        string token = friendsList.substr(0, pos);
                        users[userCount]->addFriend(token);
                        friendsList.erase(0, pos + 1);
                    }
                }
                
                userCount++;
            }
        }
        else if (line == "POSTS_START") {
            getline(file, line);
            int totalPosts = stoi(line);
            
            for (int i = 0; i < totalPosts; i++) {
                string postIdStr, username, content, likesStr, timestampStr, commentsData;
                
                getline(file, postIdStr);
                int postId = stoi(postIdStr);
                getline(file, username);
                getline(file, content);
                getline(file, likesStr);
                int likes = stoi(likesStr);
                getline(file, timestampStr);
                time_t timestamp = stol(timestampStr);
                getline(file, commentsData); // NEW: Load comments data
                getline(file, line); // POST_END
                
                posts[postCount] = new Post(postId, username, content);
                
                // Set likes
                for (int j = 0; j < likes; j++) {
                    posts[postCount]->likePost();
                }
                
                // NEW: Load comments
                if (commentsData != "none") {
                    size_t pos = 0;
                    while ((pos = commentsData.find("||")) != string::npos) {
                        string commentPair = commentsData.substr(0, pos);
                        size_t sepPos = commentPair.find("|");
                        if (sepPos != string::npos) {
                            string commentUser = commentPair.substr(0, sepPos);
                            string commentContent = commentPair.substr(sepPos + 1);
                            posts[postCount]->addComment(commentUser, commentContent);
                        }
                        commentsData.erase(0, pos + 2);
                    }
                }
                
                postCount++;
            }
        }
    }
    
    file.close();
    cout << "Database loaded: " << userCount << " users, " << postCount << " posts." << endl;
    return true;
}

void Database::initializeDefaultData(User* users[], int& userCount, Post* posts[], int& postCount) {
    // Create some default users if no database exists
    if (userCount == 0) {
        users[0] = new User("admin", "admin123");
        users[0]->setProfileInfo("System Administrator");
        users[1] = new User("john", "john123");
        users[1]->setProfileInfo("Hello! I'm John.");
        users[2] = new User("sara", "sara123");
        users[2]->setProfileInfo("CS Student at University");
        
        userCount = 3;
        
        // Add some friends
        users[0]->addFriend("john");
        users[0]->addFriend("sara");
        users[1]->addFriend("sara");
    }
    
    // Create some default posts if no database exists
    if (postCount == 0) {
        posts[0] = new Post(1, "admin", "Welcome to ConnectHub Social Media!");
        posts[1] = new Post(2, "john", "Just finished my Data Structures project! #coding");
        posts[2] = new Post(3, "sara", "Beautiful day for studying in the park :)");
        
        postCount = 3;
        
        // Add some likes
        posts[0]->likePost();
        posts[0]->likePost();
        posts[1]->likePost();
        
        // Add some comments
        posts[0]->addComment("john", "Great platform!");
        posts[1]->addComment("sara", "Congratulations John!");
    }
}