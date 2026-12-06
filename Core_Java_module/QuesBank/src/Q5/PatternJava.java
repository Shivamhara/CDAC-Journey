package Q5;

public class PatternJava {
    public static void main(String[] args) {

        int n = 5;

        // First row
        for (int i = 1; i <= n; i++) {
            System.out.print("* ");
        }
        
        System.out.println();

        // Middle rows
        for (int i = 2; i < n; i++) {
            System.out.print("* ");

            for (int j = 2; j < n; j++) {
                if (i == 3 && j == 2) {
                    System.out.print("JAVA  ");
                }else if(i!=3){
                    System.out.print("  ");
                }
            }

            System.out.println("*");
        }

        // Last row
        for (int i = 1; i <= n; i++) {
            System.out.print("* ");
        }
    }
}

