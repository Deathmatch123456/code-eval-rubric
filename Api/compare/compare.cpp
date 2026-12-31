#include <algorithm>
#include <fstream>
#include <iostream>
#include <string>
#include <vector>

using Lines = std::vector<std::string>;

bool read(const char* path, Lines& lines) {
    std::ifstream file(path);
    if (!file) return false;
    for (std::string line; std::getline(file, line);) {
        if (!line.empty() && line.back() == '\r') line.pop_back();
        lines.push_back(line);
        if (lines.size() > 5000) return false;
    }
    return true;
}

int main(int argc, char* argv[]) {
    Lines a, b;
    if (argc != 3 || !read(argv[1], a) || !read(argv[2], b)) {
        std::cerr << "Usage: compare fileA fileB (up to 5000 lines each)\n";
        return 1;
    }

    // Longest common subsequence of lines
    std::vector<std::vector<int>> t(a.size() + 1, std::vector<int>(b.size() + 1, 0));
    for (size_t i = a.size(); i-- > 0;)
        for (size_t j = b.size(); j-- > 0;)
            t[i][j] = a[i] == b[j] ? t[i + 1][j + 1] + 1 : std::max(t[i + 1][j], t[i][j + 1]);

    size_t i = 0, j = 0;
    while (i < a.size() || j < b.size()) {
        if (i < a.size() && j < b.size() && a[i] == b[j]) { ++i; ++j; }
        else if (j == b.size() || (i < a.size() && t[i + 1][j] >= t[i][j + 1])) std::cout << "- " << a[i++] << '\n';
        else std::cout << "+ " << b[j++] << '\n';
    }

    size_t total = a.size() + b.size();
    std::cout << "Similarity: " << (total ? 200 * t[0][0] / total : 100) << "%\n";
}
