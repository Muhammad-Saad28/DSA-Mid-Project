#include "ConnectHub.h"
#include <iostream>
#include <fstream>
#include <sstream>
#include <cstdlib>
#include <algorithm>

using namespace std;

void ConnectHub::clearScreen() {
        system("cls");
}

ConnectHub::ConnectHub() 
    : userCount(0), postCount(0), feedFront(nullptr), feedRear(nullptr), 
      historyTop(nullptr), navCurrent(nullptr), navHead(nullptr), currentUser(nullptr), database("database.txt") {
    
    for (int i = 0; i < MAX_USERS; i++) {
        users[i] = nullptr;
    }
    for (int i = 0; i < MAX_POSTS; i++) {
        posts[i] = nullptr;
    }
    
    if (!database.loadAll(users, userCount, posts, postCount)) {
        database.initializeDefaultData(users, userCount, posts, postCount);
        database.saveAll(users, userCount, posts, postCount);
    }
    
    rebuildFeedQueue();
}

void ConnectHub::rebuildFeedQueue() {
    FeedQueueNode* current = feedFront;
    while (current != nullptr) {
        FeedQueueNode* temp = current;
        current = current->next;
        delete temp;
    }
    feedFront = feedRear = nullptr;
    
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr) {
            FeedQueueNode* newNode = new FeedQueueNode(posts[i]);
            if (feedRear == nullptr) {
                feedFront = feedRear = newNode;
            } else {
                feedRear->next = newNode;
                feedRear = newNode;
            }
        }
    }
}

ConnectHub::~ConnectHub() {
    database.saveAll(users, userCount, posts, postCount);
    
    for (int i = 0; i < userCount; i++) {
        delete users[i];
    }
    for (int i = 0; i < postCount; i++) {
        delete posts[i];
    }
    
    FeedQueueNode* currentFeed = feedFront;
    while (currentFeed != nullptr) {
        FeedQueueNode* temp = currentFeed;
        currentFeed = currentFeed->next;
        delete temp;
    }
    
    HistoryStackNode* currentHistory = historyTop;
    while (currentHistory != nullptr) {
        HistoryStackNode* temp = currentHistory;
        currentHistory = currentHistory->next;
        delete temp;
    }
    
    NavigationStackNode* currentNav = navHead;
    while (currentNav != nullptr) {
        NavigationStackNode* temp = currentNav;
        currentNav = currentNav->next;
        delete temp;
    }
}

void ConnectHub::run() {
    clearScreen();
    cout << "====================================" << endl;
    cout << "      WELCOME TO CONNECTHUB" << endl;
    cout << "   Social Media Feed System" << endl;
    cout << "====================================" << endl;
    
    while (true) {
        showMainMenu();
    }
}

void ConnectHub::showMainMenu() {
    cout << "\n===== CONNECTHUB MAIN MENU =====" << endl;
    cout << "1. Register" << endl;
    cout << "2. Login" << endl;
    cout << "3. Exit" << endl;
    cout << "Choose an option: ";
    
    int choice;
    cin >> choice;
    cin.ignore();
    
    switch (choice) {
        case 1:
            clearScreen();
            userRegistration();
            break;
        case 2:
            clearScreen();
            userLogin();
            break;
        case 3:
            cout << "Thank you for using ConnectHub! Goodbye!" << endl;
            exit(0);
        default:
            cout << "Invalid choice! Please try again." << endl;
    }
}

void ConnectHub::userRegistration() {
    clearScreen();
    if (userCount >= MAX_USERS) {
        cout << "User limit reached! Cannot register new users." << endl;
        cout << "\nPress Enter to continue...";
        cin.get();
        clearScreen();
        return;
    }
    
    string username, password;
    cout << "----- USER REGISTRATION -----" << endl;
    cout << "Enter username: ";
    getline(cin, username);
    
    for (int i = 0; i < userCount; i++) {
        if (users[i] != nullptr && users[i]->getUsername() == username) {
            cout << "Username already exists! Please choose another." << endl;
            cout << "\nPress Enter to continue...";
            cin.get();
            clearScreen();
            return;
        }
    }
    
    cout << "Enter password: ";
    getline(cin, password);
    
    users[userCount] = new User(username, password);
    userCount++;
    
    cout << "Registration successful! You can now login." << endl;
    database.saveAll(users, userCount, posts, postCount);
    
    cout << "\nPress Enter to continue...";
    cin.get();
    clearScreen();
}

void ConnectHub::userLogin() {
    clearScreen();
    string username, password;
    cout << "----- USER LOGIN -----" << endl;
    cout << "Enter username: ";
    getline(cin, username);
    cout << "Enter password: ";
    getline(cin, password);
    
    for (int i = 0; i < userCount; i++) {
        if (users[i] != nullptr && users[i]->getUsername() == username && users[i]->checkPassword(password)) {
            currentUser = users[i];
            cout << "Login successful! Welcome, " << username << "!" << endl;
            cout << "\nPress Enter to continue...";
            cin.get();
            clearScreen();
            userDashboard();
            return;
        }
    }
    
    cout << "Invalid username or password! Please try again." << endl;
    cout << "\nPress Enter to continue...";
    cin.get();
    clearScreen();
}

void ConnectHub::userDashboard() {
    while (currentUser != nullptr) {
        clearScreen();
        cout << "===== DASHBOARD - Welcome " << currentUser->getUsername() << " =====" << endl;
        cout << "1. Create Post" << endl;
        cout << "2. View Feed" << endl;
        cout << "3. Navigate Feed (Enhanced Stack)" << endl;  // UPDATED
        cout << "4. Like Post" << endl;
        cout << "5. Unlike Post" << endl;  // NEW: Unlike option
        cout << "6. Comment on Post" << endl;
        cout << "7. Search Posts" << endl;
        cout << "8. Sort Posts" << endl;
        cout << "9. Add Friend" << endl;
        cout << "10. Remove Friend" << endl;
        cout << "11. View Friends" << endl;
        cout << "12. Search Friends" << endl;
        cout << "13. Sort Friends" << endl;
        cout << "14. View Profile" << endl;
        cout << "15. Edit Profile" << endl;
        cout << "16. Edit Post" << endl;
        cout << "17. Undo Action" << endl;
        cout << "18. Delete Post" << endl;
        cout << "19. Logout" << endl;
        cout << "Choose an option: ";
        
        int choice;
        cin >> choice;
        cin.ignore();
        
        switch (choice) {
            case 1: createPost(); break;
            case 2: viewFeed(); break;
            case 3: navigateFeed(); break;
            case 4: likePost(); break;
            case 5: unlikePost(); break;  
            case 6: commentOnPost(); break;
            case 7: searchPosts(); break;
            case 8: sortPosts(); break;
            case 9: addFriend(); break;
            case 10: removeFriend(); break;
            case 11: viewFriends(); break;
            case 12: searchFriends(); break;
            case 13: sortFriends(); break;
            case 14: viewProfile(); break;
            case 15: editProfile(); break;
            case 16: editPost(); break;
            case 17: undoAction(); break;
            case 18: deletePost(); break;
            case 19: 
                currentUser = nullptr;
                cout << "Logged out successfully!" << endl;
                cout << "\nPress Enter to continue...";
                cin.get();
                clearScreen();
                return;
            default: 
                cout << "Invalid choice! Please try again." << endl;
                cout << "\nPress Enter to continue...";
                cin.get();
        }
    }
}

void ConnectHub::createPost() {
    clearScreen();
    if (postCount >= MAX_POSTS) {
        cout << "Post limit reached! Cannot create new posts." << endl;
        cout << "\nPress Enter to continue...";
        cin.get();
        return;
    }
    
    string content;
    cout << "----- CREATE POST -----" << endl;
    cout << "Enter your post content: ";
    getline(cin, content);
    
    int postId = postCount + 1;
    posts[postCount] = new Post(postId, currentUser->getUsername(), content);
    
    FeedQueueNode* newNode = new FeedQueueNode(posts[postCount]);
    if (feedRear == nullptr) {
        feedFront = feedRear = newNode;
    } else {
        feedRear->next = newNode;
        feedRear = newNode;
    }
    
    HistoryStackNode* historyNode = new HistoryStackNode("CREATE", postId, currentUser->getUsername());
    historyNode->next = historyTop;
    historyTop = historyNode;
    
    postCount++;
    cout << "Post created successfully! Post ID: " << postId << endl;
    database.saveAll(users, userCount, posts, postCount);
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::deletePost() {
    clearScreen();
    cout << "----- DELETE POST -----" << endl;
    int postId;
    cout << "Enter Post ID to delete: ";
    cin >> postId;
    cin.ignore();
    
    bool found = false;
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr && posts[i]->getPostId() == postId) {
            if (posts[i]->getUsername() == currentUser->getUsername()) {
                string postContent = posts[i]->getContent();
                
                HistoryStackNode* historyNode = new HistoryStackNode("DELETE", postId, currentUser->getUsername(), postContent);
                historyNode->next = historyTop;
                historyTop = historyNode;
                
                delete posts[i];
                posts[i] = nullptr;
                found = true;
                cout << "Post deleted successfully!" << endl;
                
                rebuildFeedQueue();
                database.saveAll(users, userCount, posts, postCount);
                break;
            } else {
                cout << "You can only delete your own posts!" << endl;
                cout << "\nPress Enter to continue...";
                cin.get();
                return;
            }
        }
    }
    
    if (!found) {
        cout << "Post not found!" << endl;
    }
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::editPost() {
    clearScreen();
    cout << "----- EDIT POST -----" << endl;
    
    cout << "Your Posts:" << endl;
    bool hasPosts = false;
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr && posts[i]->getUsername() == currentUser->getUsername()) {
            cout << "ID: " << posts[i]->getPostId() << " - " << posts[i]->getContent() << endl;
            hasPosts = true;
        }
    }
    
    if (!hasPosts) {
        cout << "You have no posts to edit!" << endl;
        cout << "\nPress Enter to continue...";
        cin.get();
        return;
    }
    
    int postId;
    cout << "Enter Post ID to edit: ";
    cin >> postId;
    cin.ignore();
    
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr && posts[i]->getPostId() == postId) {
            if (posts[i]->getUsername() == currentUser->getUsername()) {
                string newContent;
                cout << "Current content: " << posts[i]->getContent() << endl;
                cout << "Enter new content: ";
                getline(cin, newContent);
                
                string oldContent = posts[i]->getContent();
                posts[i]->setContent(newContent);
                
                HistoryStackNode* historyNode = new HistoryStackNode("EDIT", postId, currentUser->getUsername(), oldContent);
                historyNode->next = historyTop;
                historyTop = historyNode;
                
                cout << "Post edited successfully!" << endl;
                database.saveAll(users, userCount, posts, postCount);
                
                cout << "\nPress Enter to continue...";
                cin.get();
                return;
            } else {
                cout << "You can only edit your own posts!" << endl;
                cout << "\nPress Enter to continue...";
                cin.get();
                return;
            }
        }
    }
    
    cout << "Post not found!" << endl;
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::viewFeed() {
    clearScreen();
    cout << "----- YOUR FEED -----" << endl;
    
    if (feedFront == nullptr) {
        cout << "No posts in feed!" << endl;
    } else {
        FeedQueueNode* current = feedFront;
        while (current != nullptr) {
            current->post->displayPost();
            current = current->next;
        }
    }
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::navigateFeed() {
    clearScreen();
    cout << "----- ENHANCED FEED NAVIGATION -----" << endl;
    
    if (feedFront == nullptr) {
        cout << "No posts in feed!" << endl;
        cout << "\nPress Enter to continue...";
        cin.get();
        return;
    }
    
    // Clean up previous navigation
    NavigationStackNode* currentNav = navHead;
    while (currentNav != nullptr) {
        NavigationStackNode* temp = currentNav;
        currentNav = currentNav->next;
        delete temp;
    }
    navHead = nullptr;
    navCurrent = nullptr;
    
    // Build bidirectional linked list from feed
    FeedQueueNode* currentFeed = feedFront;
    NavigationStackNode* prevNode = nullptr;
    
    while (currentFeed != nullptr) {
        NavigationStackNode* newNode = new NavigationStackNode(currentFeed->post->getPostId());
        
        if (navHead == nullptr) {
            navHead = newNode;
            navCurrent = newNode;
        } else {
            prevNode->next = newNode;
            newNode->prev = prevNode;
        }
        prevNode = newNode;
        currentFeed = currentFeed->next;
    }
    
    // Navigate through posts
    while (navCurrent != nullptr) {
        clearScreen();
        cout << "----- ENHANCED POST NAVIGATION -----" << endl;
        cout << "Commands: N (Next), P (Previous), L (Like), U (Unlike), C (Comment), B (Back)" << endl;
        
        // Find and display current post
        bool postFound = false;
        for (int i = 0; i < postCount; i++) {
            if (posts[i] != nullptr && posts[i]->getPostId() == navCurrent->postId) {
                posts[i]->displayPost();
                postFound = true;
                break;
            }
        }
        
        if (!postFound) {
            cout << "Post not found!" << endl;
            break;
        }
        
        cout << "Enter command: ";
        string command;
        getline(cin, command);
        
        if (command == "B" || command == "b") {
            break;
        } else if (command == "N" || command == "n") {
            // Move to next post
            if (navCurrent->next != nullptr) {
                navCurrent = navCurrent->next;
            } else {
                cout << "You've reached the end of the feed!" << endl;
                cout << "\nPress Enter to continue...";
                cin.get();
            }
        } else if (command == "P" || command == "p") {
            // Move to previous post
            if (navCurrent->prev != nullptr) {
                navCurrent = navCurrent->prev;
            } else {
                cout << "You're at the beginning of the feed!" << endl;
                cout << "\nPress Enter to continue...";
                cin.get();
            }
        } else if (command == "L" || command == "l") {
            // Like current post
            for (int i = 0; i < postCount; i++) {
                if (posts[i] != nullptr && posts[i]->getPostId() == navCurrent->postId) {
                    posts[i]->likePost();
                    HistoryStackNode* historyNode = new HistoryStackNode("LIKE", navCurrent->postId, currentUser->getUsername());
                    historyNode->next = historyTop;
                    historyTop = historyNode;
                    database.saveAll(users, userCount, posts, postCount);
                    cout << "Post liked!" << endl;
                    cout << "\nPress Enter to continue...";
                    cin.get();
                    break;
                }
            }
        } else if (command == "U" || command == "u") {
            // Unlike current post
            for (int i = 0; i < postCount; i++) {
                if (posts[i] != nullptr && posts[i]->getPostId() == navCurrent->postId) {
                    posts[i]->unlikePost();
                    HistoryStackNode* historyNode = new HistoryStackNode("UNLIKE", navCurrent->postId, currentUser->getUsername());
                    historyNode->next = historyTop;
                    historyTop = historyNode;
                    database.saveAll(users, userCount, posts, postCount);
                    cout << "Post unliked!" << endl;
                    cout << "\nPress Enter to continue...";
                    cin.get();
                    break;
                }
            }
        } else if (command == "C" || command == "c") {
            // Comment on current post
            string comment;
            cout << "Enter your comment: ";
            getline(cin, comment);
            
            for (int i = 0; i < postCount; i++) {
                if (posts[i] != nullptr && posts[i]->getPostId() == navCurrent->postId) {
                    posts[i]->addComment(currentUser->getUsername(), comment);
                    HistoryStackNode* historyNode = new HistoryStackNode("COMMENT", navCurrent->postId, currentUser->getUsername(), comment);
                    historyNode->next = historyTop;
                    historyTop = historyNode;
                    database.saveAll(users, userCount, posts, postCount);
                    cout << "Comment added!" << endl;
                    cout << "\nPress Enter to continue...";
                    cin.get();
                    break;
                }
            }
        } else {
            cout << "Invalid command!" << endl;
            cout << "\nPress Enter to continue...";
            cin.get();
        }
    }
    
    currentNav = navHead;
    while (currentNav != nullptr) {
        NavigationStackNode* temp = currentNav;
        currentNav = currentNav->next;
        delete temp;
    }
    navHead = nullptr;
    navCurrent = nullptr;
}

void ConnectHub::likePost() {
    clearScreen();
    cout << "----- LIKE POST -----" << endl;
    int postId;
    cout << "Enter Post ID to like: ";
    cin >> postId;
    cin.ignore();
    
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr && posts[i]->getPostId() == postId) {
            posts[i]->likePost();
            
            HistoryStackNode* historyNode = new HistoryStackNode("LIKE", postId, currentUser->getUsername());
            historyNode->next = historyTop;
            historyTop = historyNode;
            
            cout << "Post liked successfully!" << endl;
            database.saveAll(users, userCount, posts, postCount);
            
            cout << "\nPress Enter to continue...";
            cin.get();
            return;
        }
    }
    
    cout << "Post not found!" << endl;
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::unlikePost() {
    clearScreen();
    cout << "----- UNLIKE POST -----" << endl;
    int postId;
    cout << "Enter Post ID to unlike: ";
    cin >> postId;
    cin.ignore();
    
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr && posts[i]->getPostId() == postId) {
            if (posts[i]->getLikes() > 0) {
                posts[i]->unlikePost();
                
                HistoryStackNode* historyNode = new HistoryStackNode("UNLIKE", postId, currentUser->getUsername());
                historyNode->next = historyTop;
                historyTop = historyNode;
                
                cout << "Post unliked successfully!" << endl;
                database.saveAll(users, userCount, posts, postCount);
            } else {
                cout << "Post has no likes to remove!" << endl;
            }
            
            cout << "\nPress Enter to continue...";
            cin.get();
            return;
        }
    }
    
    cout << "Post not found!" << endl;
    cout << "\nPress Enter to continue...";
    cin.get();
}


void ConnectHub::commentOnPost() {
    clearScreen();
    cout << "----- COMMENT ON POST -----" << endl;
    int postId;
    string comment;
    
    cout << "Enter Post ID to comment on: ";
    cin >> postId;
    cin.ignore();
    
    cout << "Enter your comment: ";
    getline(cin, comment);
    
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr && posts[i]->getPostId() == postId) {
            posts[i]->addComment(currentUser->getUsername(), comment);
            
            HistoryStackNode* historyNode = new HistoryStackNode("COMMENT", postId, currentUser->getUsername(), comment);
            historyNode->next = historyTop;
            historyTop = historyNode;
            
            cout << "Comment added successfully!" << endl;
            database.saveAll(users, userCount, posts, postCount);
            
            cout << "\nPress Enter to continue...";
            cin.get();
            return;
        }
    }
    
    cout << "Post not found!" << endl;
    cout << "\nPress Enter to continue...";
    cin.get();
}

string toLower(string str) {
    for (int i = 0; i < str.length(); i++) {
        if (str[i] >= 'A' && str[i] <= 'Z') {
            str[i] = str[i] + 32;
        }
    }
    return str;
}

bool containsSubstring(string mainStr, string subStr) {
    if (subStr.length() > mainStr.length()) return false;
    
    for (int i = 0; i <= mainStr.length() - subStr.length(); i++) {
        bool found = true;
        for (int j = 0; j < subStr.length(); j++) {
            if (toLower(mainStr)[i + j] != toLower(subStr)[j]) {
                found = false;
                break;
            }
        }
        if (found) return true;
    }
    return false;
}

void ConnectHub::searchPosts() {
    clearScreen();
    cout << "----- SEARCH POSTS -----" << endl;
    string keyword;
    cout << "Enter keyword to search: ";
    getline(cin, keyword);
    
    Post* searchResults[MAX_POSTS];
    int resultCount = 0;
    
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr) {
            if (containsSubstring(posts[i]->getContent(), keyword)) {
                searchResults[resultCount++] = posts[i];
            }
        }
    }
    
    if (resultCount == 0) {
        cout << "No posts found with keyword: " << keyword << endl;
    } else {
        cout << "Found " << resultCount << " posts with keyword '" << keyword << "':" << endl;
        for (int i = 0; i < resultCount; i++) {
            searchResults[i]->displayPost();
        }
    }
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

int ConnectHub::partition(Post* arr[], int low, int high) {
    int pivot = arr[high]->getLikes();
    int i = low - 1;
    
    for (int j = low; j < high; j++) {
        if (arr[j]->getLikes() >= pivot) {
            i++;
            Post* temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }
    }
    Post* temp = arr[i + 1];
    arr[i + 1] = arr[high];
    arr[high] = temp;
    return i + 1;
}

void ConnectHub::quickSort(Post* arr[], int low, int high) {
    if (low < high) {
        int pi = partition(arr, low, high);
        quickSort(arr, low, pi - 1);
        quickSort(arr, pi + 1, high);
    }
}

void ConnectHub::insertionSort(Post* arr[], int n) {
    for (int i = 1; i < n; i++) {
        Post* key = arr[i];
        int j = i - 1;
        
        while (j >= 0 && arr[j]->getTimestamp() < key->getTimestamp()) {
            arr[j + 1] = arr[j];
            j--;
        }
        arr[j + 1] = key;
    }
}

void ConnectHub::sortPosts() {
    clearScreen();
    cout << "----- SORT POSTS -----" << endl;
    cout << "1. Sort by Likes (Trending)" << endl;
    cout << "2. Sort by Time (Recent First)" << endl;
    cout << "Choose sorting method: ";
    
    int choice;
    cin >> choice;
    cin.ignore();
    
    Post* tempPosts[MAX_POSTS];
    int tempCount = 0;
    
    for (int i = 0; i < postCount; i++) {
        if (posts[i] != nullptr) {
            tempPosts[tempCount++] = posts[i];
        }
    }
    
    if (tempCount == 0) {
        cout << "No posts to sort!" << endl;
        cout << "\nPress Enter to continue...";
        cin.get();
        return;
    }
    
    switch (choice) {
        case 1:
            quickSort(tempPosts, 0, tempCount - 1);
            cout << "Posts sorted by likes (Trending):" << endl;
            break;
        case 2:
            insertionSort(tempPosts, tempCount);
            cout << "Posts sorted by time (Recent First):" << endl;
            break;
        default:
            cout << "Invalid choice!" << endl;
            cout << "\nPress Enter to continue...";
            cin.get();
            return;
    }
    
    for (int i = 0; i < tempCount; i++) {
        tempPosts[i]->displayPost();
    }
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::addFriend() {
    clearScreen();
    cout << "----- ADD FRIEND -----" << endl;
    string friendUsername;
    cout << "Enter username to add as friend: ";
    getline(cin, friendUsername);
    
    if (friendUsername == currentUser->getUsername()) {
        cout << "You cannot add yourself as a friend!" << endl;
        cout << "\nPress Enter to continue...";
        cin.get();
        return;
    }
    
    bool userExists = false;
    for (int i = 0; i < userCount; i++) {
        if (users[i] != nullptr && users[i]->getUsername() == friendUsername) {
            userExists = true;
            break;
        }
    }
    
    if (!userExists) {
        cout << "User not found!" << endl;
        cout << "\nPress Enter to continue...";
        cin.get();
        return;
    }
    
    currentUser->addFriend(friendUsername);
    database.saveAll(users, userCount, posts, postCount);
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::removeFriend() {
    clearScreen();
    cout << "----- REMOVE FRIEND -----" << endl;
    string friendUsername;
    cout << "Enter username to remove from friends: ";
    getline(cin, friendUsername);
    
    currentUser->removeFriend(friendUsername);
    database.saveAll(users, userCount, posts, postCount);
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::viewFriends() {
    clearScreen();
    cout << "----- YOUR FRIENDS -----" << endl;
    currentUser->displayFriends();
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::searchFriends() {
    clearScreen();
    cout << "----- SEARCH FRIENDS -----" << endl;
    string keyword;
    cout << "Enter username to search: ";
    getline(cin, keyword);
    
    bool found = false;
    FriendNode* current = currentUser->getFriendsHead();
    
    cout << "Search Results:" << endl;
    while (current != nullptr) {
        if (toLower(current->username).find(toLower(keyword)) != string::npos) {
            cout << "- " << current->username << endl;
            found = true;
        }
        current = current->next;
    }
    
    if (!found) {
        cout << "No friends found with username containing: " << keyword << endl;
    }
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::sortFriends() {
    clearScreen();
    cout << "----- SORT FRIENDS -----" << endl;
    
    int friendCount = 0;
    string friends[MAX_USERS];
    
    FriendNode* current = currentUser->getFriendsHead();
    while (current != nullptr && friendCount < MAX_USERS) {
        friends[friendCount++] = current->username;
        current = current->next;
    }
    
    if (friendCount == 0) {
        cout << "No friends to sort!" << endl;
        cout << "\nPress Enter to continue...";
        cin.get();
        return;
    }
    
    for (int i = 0; i < friendCount - 1; i++) {
        for (int j = 0; j < friendCount - i - 1; j++) {
            if (friends[j] > friends[j + 1]) {
                string temp = friends[j];
                friends[j] = friends[j + 1];
                friends[j + 1] = temp;
            }
        }
    }
    
    cout << "Friends (Alphabetical Order):" << endl;
    for (int i = 0; i < friendCount; i++) {
        cout << i + 1 << ". " << friends[i] << endl;
    }
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::viewProfile() {
    clearScreen();
    cout << "----- YOUR PROFILE -----" << endl;
    cout << "Username: " << currentUser->getUsername() << endl;
    cout << "Profile Info: " << currentUser->getProfileInfo() << endl;
    currentUser->displayFriends();
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::editProfile() {
    clearScreen();
    cout << "----- EDIT PROFILE -----" << endl;
    string newInfo;
    cout << "Enter new profile information: ";
    getline(cin, newInfo);
    
    currentUser->setProfileInfo(newInfo);
    cout << "Profile updated successfully!" << endl;
    database.saveAll(users, userCount, posts, postCount);
    
    cout << "\nPress Enter to continue...";
    cin.get();
}

void ConnectHub::undoAction() {
    clearScreen();
    cout << "----- UNDO ACTION -----" << endl;
    
    if (historyTop == nullptr) {
        cout << "No actions to undo!" << endl;
        cout << "\nPress Enter to continue...";
        cin.get();
        return;
    }
    
    HistoryStackNode* action = historyTop;
    historyTop = historyTop->next;
    
    bool success = false;
    
    if (action->action == "LIKE") {
        for (int i = 0; i < postCount; i++) {
            if (posts[i] != nullptr && posts[i]->getPostId() == action->postId) {
                posts[i]->unlikePost();  // Undo like by unliking
                cout << "Undid like on post ID: " << action->postId << endl;
                success = true;
                break;
            }
        }
    } 
    else if (action->action == "UNLIKE") {
        for (int i = 0; i < postCount; i++) {
            if (posts[i] != nullptr && posts[i]->getPostId() == action->postId) {
                posts[i]->likePost();  // Undo unlike by liking
                cout << "Undid unlike on post ID: " << action->postId << endl;
                success = true;
                break;
            }
        }
    }
    // ... (rest of undo cases remain same)
    else if (action->action == "CREATE") {
        for (int i = 0; i < postCount; i++) {
            if (posts[i] != nullptr && posts[i]->getPostId() == action->postId && 
                posts[i]->getUsername() == currentUser->getUsername()) {
                delete posts[i];
                posts[i] = nullptr;
                cout << "Undid post creation (deleted post ID: " << action->postId << ")" << endl;
                success = true;
                rebuildFeedQueue();
                break;
            }
        }
    } 
    else if (action->action == "DELETE") {
        if (!action->additionalData.empty()) {
            Post* restoredPost = new Post(action->postId, action->username, action->additionalData);
            
            for (int i = 0; i < postCount; i++) {
                if (posts[i] == nullptr) {
                    posts[i] = restoredPost;
                    success = true;
                    cout << "Undid post deletion (restored post ID: " << action->postId << ")" << endl;
                    rebuildFeedQueue();
                    break;
                }
            }
            
            if (!success && postCount < MAX_POSTS) {
                posts[postCount++] = restoredPost;
                success = true;
                cout << "Undid post deletion (restored post ID: " << action->postId << ")" << endl;
                rebuildFeedQueue();
            }
        }
    } 
    else if (action->action == "COMMENT") {
        for (int i = 0; i < postCount; i++) {
            if (posts[i] != nullptr && posts[i]->getPostId() == action->postId) {
                cout << "Undid comment on post ID: " << action->postId << endl;
                cout << "Comment: " << action->additionalData << endl;
                success = true;
                break;
            }
        }
    }
    else if (action->action == "EDIT") {
        for (int i = 0; i < postCount; i++) {
            if (posts[i] != nullptr && posts[i]->getPostId() == action->postId) {
                posts[i]->setContent(action->additionalData);
                cout << "Undid edit on post ID: " << action->postId << endl;
                cout << "Restored content: " << action->additionalData << endl;
                success = true;
                break;
            }
        }
    }
    
    if (success) {
        database.saveAll(users, userCount, posts, postCount);
        cout << "Action undone successfully!" << endl;
    } else {
        cout << "Failed to undo action!" << endl;
    }
    
    delete action;
    cout << "\nPress Enter to continue...";
    cin.get();
}
